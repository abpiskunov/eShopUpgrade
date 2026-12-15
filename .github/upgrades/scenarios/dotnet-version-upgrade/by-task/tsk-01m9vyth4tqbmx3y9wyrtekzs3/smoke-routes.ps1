# Route smoke check for eShopLegacyMVC (UseMockData=true).
# Usage: pwsh ./smoke-routes.ps1 [-Port 5199] [-NoBuild] [-IdentityConnectionString <conn>] [-LegacyUserEmail <e> -LegacyUserPassword <p>]
# The Identity flow needs SQL Server or LocalDB. By default the script creates a uniquely named LocalDB database and
# drops only that database afterwards. A connection string you pass is never dropped. The optional legacy user must
# already exist in the target (for example an ASP.NET Identity 2 database) and is logged in as an extra check.
param(
    [int]$Port = 5199,
    [switch]$NoBuild,
    [string]$IdentityConnectionString = '',
    [string]$LegacyUserEmail = '',
    [string]$LegacyUserPassword = ''
)

$createdDb = $null
if (-not $IdentityConnectionString) {
    $createdDb = 'eShopSmoke_' + [guid]::NewGuid().ToString('N').Substring(0, 8)
    $IdentityConnectionString = "Data Source=(LocalDb)\MSSQLLocalDB; Initial Catalog=$createdDb; Integrated Security=True"
}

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
$env:ConnectionStrings__IdentityDBContext = $IdentityConnectionString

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
    function Get-Token($page) {
        if ($page -and $page.Content -match 'name="__RequestVerificationToken"[^>]*value="([^"]+)"') { return $Matches[1] }
        return ''
    }

    # Anonymous UserInfo challenges to the login page.
    Check GET 'UserInfo' @(200) -finalUri '^/Account/Login$' | Out-Null
    Check GET 'Account/Login' @(200) | Out-Null
    Check GET 'Account/Register' @(200) | Out-Null

    $email = "smoke$([guid]::NewGuid().ToString('N').Substring(0,8))@example.com"
    $pwd = 'Smoke!Pass1'
    $a = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    $reg = Check GET 'Account/Register' @(200) -session $a
    Check POST 'Account/Register' @(200) -session $a -finalUri '^/Catalog$|^/$' `
        -form @{ __RequestVerificationToken = (Get-Token $reg); Email = $email; Password = $pwd; ConfirmPassword = $pwd } | Out-Null
    $ui = Check GET 'UserInfo' @(200) -session $a -finalUri '^/UserInfo$'
    if (-not $ui -or $ui.Content -notmatch [regex]::Escape($email)) { $script:failures++; Write-Host 'UserInfo does not show the registered user: FAIL' }
    $landing = Check GET 'Catalog' @(200) -session $a
    Check POST 'Account/LogOff' @(200) -session $a -finalUri '^/Catalog$|^/$' -form @{ __RequestVerificationToken = (Get-Token $landing) } | Out-Null
    Check GET 'UserInfo' @(200) -session $a -finalUri '^/Account/Login$' | Out-Null

    # Log in again with the registered account, then try a wrong password.
    $b = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    $login = Check GET 'Account/Login' @(200) -session $b
    Check POST 'Account/Login' @(200) -session $b -finalUri '^/Catalog$|^/$' `
        -form @{ __RequestVerificationToken = (Get-Token $login); Email = $email; Password = $pwd } | Out-Null
    $ui = Check GET 'UserInfo' @(200) -session $b -finalUri '^/UserInfo$'
    if (-not $ui -or $ui.Content -notmatch [regex]::Escape($email)) { $script:failures++; Write-Host 'UserInfo after login does not show the user: FAIL' }
    $c2 = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    $login = Check GET 'Account/Login' @(200) -session $c2
    $bad = Check POST 'Account/Login' @(200) -session $c2 `
        -form @{ __RequestVerificationToken = (Get-Token $login); Email = $email; Password = 'Wrong!Pass1' }
    if (-not $bad -or $bad.Content -notmatch 'Invalid login attempt') { $script:failures++; Write-Host 'Bad password not rejected: FAIL' }
    if ($LegacyUserEmail) {
        $d = New-Object Microsoft.PowerShell.Commands.WebRequestSession
        $login = Check GET 'Account/Login' @(200) -session $d
        Check POST 'Account/Login' @(200) -session $d -finalUri '^/Catalog$|^/$' `
            -form @{ __RequestVerificationToken = (Get-Token $login); Email = $LegacyUserEmail; Password = $LegacyUserPassword } | Out-Null
        $ui = Check GET 'UserInfo' @(200) -session $d -finalUri '^/UserInfo$'
        if (-not $ui -or $ui.Content -notmatch [regex]::Escape($LegacyUserEmail)) { $script:failures++; Write-Host 'UserInfo does not show the legacy user: FAIL' }
    }
}
finally {
    Stop-Process -Id $procId -ErrorAction SilentlyContinue
    if ($createdDb -and (Get-Command sqlcmd -ErrorAction SilentlyContinue)) {
        Start-Sleep -Seconds 1
        sqlcmd -S '(localdb)\MSSQLLocalDB' -Q "IF DB_ID('$createdDb') IS NOT NULL BEGIN ALTER DATABASE [$createdDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$createdDb] END" | Out-Null
    }
}

if ($script:failures -gt 0) { Write-Host "$($script:failures) check(s) failed"; exit 1 }
Write-Host 'All smoke checks passed'
