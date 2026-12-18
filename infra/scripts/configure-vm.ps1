param(
    [Parameter(Mandatory)][string]$ShareUser,
    [Parameter(Mandatory)][string]$SharePasswordB64,
    [string]$ShareName = 'eShopFiles',
    [string]$SharePath = 'C:\eShopFiles',
    [string]$QueueName = 'newitems'
)
$ErrorActionPreference = 'Stop'

# IIS + ASP.NET 4.x and MSMQ (FileService/CatalogController dependencies)
Install-WindowsFeature Web-Server, Web-Asp-Net45, Web-Net-Ext45, Web-Mgmt-Console, NET-Framework-45-ASPNET, MSMQ-Server -IncludeManagementTools | Out-Null

# Local service account used by FileService (Windows logon impersonation)
$sharePassword = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($SharePasswordB64))
$secure = ConvertTo-SecureString $sharePassword -AsPlainText -Force
Remove-Variable sharePassword
if (Get-LocalUser -Name $ShareUser -ErrorAction SilentlyContinue) {
    # Re-runs (e.g. password rotation changes protectedSettings) reconcile the existing account
    Set-LocalUser -Name $ShareUser -Password $secure -PasswordNeverExpires $true -UserMayChangePassword $false
    Enable-LocalUser -Name $ShareUser
} else {
    New-LocalUser -Name $ShareUser -Password $secure -PasswordNeverExpires -UserMayNotChangePassword | Out-Null
}

# SMB share backing files:BasePath
if (-not (Test-Path $SharePath)) { New-Item -ItemType Directory -Path $SharePath | Out-Null }
if (-not (Get-SmbShare -Name $ShareName -ErrorAction SilentlyContinue)) {
    New-SmbShare -Name $ShareName -Path $SharePath -FullAccess "$env:COMPUTERNAME\$ShareUser" | Out-Null
}
icacls $SharePath /grant "${env:COMPUTERNAME}\${ShareUser}:(OI)(CI)M" | Out-Null

# Private queue used by NewItemQueuePath
Add-Type -AssemblyName System.Messaging
$queue = ".\private`$\$QueueName"
if (-not [System.Messaging.MessageQueue]::Exists($queue)) {
    $q = [System.Messaging.MessageQueue]::Create($queue)
    $q.SetPermissions('IIS APPPOOL\DefaultAppPool', [System.Messaging.MessageQueueAccessRights]::FullControl, [System.Messaging.AccessControlEntryType]::Allow)
}
