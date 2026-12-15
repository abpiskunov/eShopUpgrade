# Route smoke check for eShopLegacyMVC (UseMockData=true).
# Usage: pwsh ./smoke-routes.ps1 [-Port 5199] [-NoBuild]
param(
    [int]$Port = 5199,
    [switch]$NoBuild
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../../../../../..')).Path
$project = Join-Path $repo 'eShopLegacyMVC/eShopLegacyMVC.csproj'
$base = "http://localhost:$Port"

if (-not $NoBuild) {
    dotnet build $project --nologo -v q
    if ($LASTEXITCODE -ne 0) { throw 'build failed' }
}

$filesDir = Join-Path ([IO.Path]::GetTempPath()) 'eshop-smoke-files'
New-Item -ItemType Directory -Force $filesDir | Out-Null
Set-Content -Path (Join-Path $filesDir 'sample.txt') -Value 'hello'
$uploadSource = Join-Path ([IO.Path]::GetTempPath()) 'eshop-smoke-upload.txt'
Set-Content -Path $uploadSource -Value 'uploaded'

$env:UseMockData = 'true'
$env:ASPNETCORE_URLS = $base
$env:Files__BasePath = $filesDir

$dll = Get-ChildItem (Join-Path $repo 'eShopLegacyMVC/bin') -Recurse -Filter eShopLegacyMVC.dll | Sort-Object LastWriteTime -Descending | Select-Object -First 1
$log = Join-Path ([IO.Path]::GetTempPath()) 'eshop-smoke.out'
$err = Join-Path ([IO.Path]::GetTempPath()) 'eshop-smoke.err'
$proc = Start-Process dotnet $dll.FullName -WorkingDirectory (Join-Path $repo 'eShopLegacyMVC') -PassThru -RedirectStandardOutput $log -RedirectStandardError $err
$procId = $proc.Id

$script:failures = 0
function Check($method, $path, $expected, $form = $null, $session = $null, $finalUri = $null) {
    $code = -1
    $r = $null
    try {
        # Redirects are followed; a redirect is asserted through the final request URI.
        $p = @{ Uri = "$base/$path"; Method = $method; SkipHttpErrorCheck = $true }
        if ($form) { $p.Form = $form }
        if ($session) { $p.WebSession = $session }
        $r = Invoke-WebRequest @p
        $code = [int]$r.StatusCode
    } catch {
        Write-Host $_.Exception.Message
    }
    $ok = $expected -contains $code
    if ($ok -and $finalUri) {
        $actual = $r.BaseResponse.RequestMessage.RequestUri.AbsolutePath
        $ok = $actual -match $finalUri
    }
    if (-not $ok) { $script:failures++ }
    Write-Host ('{0,-5} {1,-34} {2} (expected {3}{4}) {5}' -f $method, $path, $code, ($expected -join '/'), $(if ($finalUri) { " via $finalUri" } else { '' }), $(if ($ok) { 'OK' } else { 'FAIL' }))
    return $r
}

try {
    $up = $false
    for ($i = 0; $i -lt 60 -and -not $up; $i++) {
        Start-Sleep -Milliseconds 500
        try { Invoke-WebRequest "$base/" -MaximumRedirection 0 -SkipHttpErrorCheck | Out-Null; $up = $true } catch { }
    }
    if (-not $up) { throw "app did not start; see $log / $err" }

    Check GET '' @(200) | Out-Null
    Check GET 'Catalog' @(200) | Out-Null
    Check GET 'Catalog?pageSize=2&pageIndex=1' @(200) | Out-Null
    Check GET 'Catalog/Details/1' @(200) | Out-Null
    Check GET 'Catalog/Create' @(200) | Out-Null
    Check GET 'Catalog/Edit/1' @(200) | Out-Null
    Check GET 'Catalog/Delete/1' @(200) | Out-Null
    Check GET 'items/1/pic' @(200) | Out-Null
    Check GET 'api/brands' @(200) | Out-Null
    Check GET 'api' @(200) | Out-Null
    Check GET 'api/files' @(200) | Out-Null
    Check GET 'api/files/1' @(200) | Out-Null

    $s = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    $page = Check GET 'AspNetSession' @(200) -session $s
    $token = ''
    if ($page -and $page.Content -match 'name="__RequestVerificationToken"[^>]*value="([^"]+)"') { $token = $Matches[1] }
    Check POST 'AspNetSession/Index' @(200) -form @{ __RequestVerificationToken = $token; Message = 'hello' } -session $s | Out-Null
    Check GET 'Documents' @(200) | Out-Null
    Check GET 'Documents/Upload' @(200) | Out-Null
    $dl = Check GET 'Documents/Download?filename=sample.txt' @(200)
    if (-not $dl -or "$($dl.Content)".Trim() -ne 'hello') { $script:failures++; Write-Host 'Download content mismatch: FAIL' }
    Check POST 'Documents/UploadDocument' @(200) -form @{ file = Get-Item $uploadSource } -finalUri '^/Documents$' | Out-Null
    # Account routes are stubbed until the Identity task: the challenge redirects to /Account/Login, which 404s for now.
    Check GET 'UserInfo' @(200, 404) -finalUri '^/Account/Login$' | Out-Null
}
finally {
    Stop-Process -Id $procId -ErrorAction SilentlyContinue
}

if ($script:failures -gt 0) { Write-Host "$($script:failures) check(s) failed"; exit 1 }
Write-Host 'All smoke checks passed'
