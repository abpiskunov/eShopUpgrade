targetScope = 'resourceGroup'

@description('Environment short name, used in resource names and tags.')
@allowed([ 'dev', 'test', 'prod' ])
param environmentName string
param location string = resourceGroup().location
@description('Prefix for resource names.')
@maxLength(10)
param workloadName string = 'eshop'

param vnetAddressPrefix string = '10.20.0.0/16'
param webSubnetPrefix string = '10.20.1.0/24'
@description('CIDR allowed to RDP. Empty = no RDP rule.')
param rdpSourceAddressPrefix string = ''

param vmSize string = 'Standard_D2s_v5'
param vmAdminUsername string = 'eshopadmin'
param shareServiceAccountName string = 'eshopfiles'
param sqlAdministratorLogin string = 'eshopsqladmin'
param sqlDatabaseSkuName string = 'S0'
param logRetentionInDays int = 30
@description('Optional principal (object ID) granted Key Vault Secrets Officer, e.g. the deploying operator.')
param operatorPrincipalId string = ''
param operatorPrincipalType string = 'User'

@secure()
@description('Supplied at deploy time (env var / pipeline secret). Never committed.')
param vmAdminPassword string
@secure()
param sqlAdministratorPassword string
@secure()
param shareServiceAccountPassword string
@secure()
param weatherApiKey string = ''

var namePrefix = '${workloadName}-${environmentName}'
var tags = {
  workload: 'eShopLegacyMVC'
  environment: environmentName
  managedBy: 'bicep'
}

module monitoring 'modules/monitoring.bicep' = {
  name: 'monitoring'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
    retentionInDays: logRetentionInDays
  }
}

module network 'modules/network.bicep' = {
  name: 'network'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
    vnetAddressPrefix: vnetAddressPrefix
    webSubnetPrefix: webSubnetPrefix
    rdpSourceAddressPrefix: rdpSourceAddressPrefix
  }
}

module keyVault 'modules/keyvault.bicep' = {
  name: 'keyvault'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
    webSubnetId: network.outputs.webSubnetId
    workspaceId: monitoring.outputs.workspaceId
    operatorPrincipalId: operatorPrincipalId
    operatorPrincipalType: operatorPrincipalType
    sqlAdminPassword: sqlAdministratorPassword
    vmAdminPassword: vmAdminPassword
    shareServicePassword: shareServiceAccountPassword
    weatherApiKey: weatherApiKey
    appInsightsInstrumentationKey: monitoring.outputs.appInsightsInstrumentationKey
  }
}

module sql 'modules/sql.bicep' = {
  name: 'sql'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
    administratorLogin: sqlAdministratorLogin
    administratorPassword: sqlAdministratorPassword
    webSubnetId: network.outputs.webSubnetId
    workspaceId: monitoring.outputs.workspaceId
    databaseSkuName: sqlDatabaseSkuName
  }
}

module vm 'modules/vm.bicep' = {
  name: 'vm'
  params: {
    location: location
    namePrefix: namePrefix
    tags: tags
    webSubnetId: network.outputs.webSubnetId
    workspaceId: monitoring.outputs.workspaceId
    vaultName: keyVault.outputs.vaultName
    adminUsername: vmAdminUsername
    adminPassword: vmAdminPassword
    vmSize: vmSize
    shareServiceAccountName: shareServiceAccountName
    shareServiceAccountPassword: shareServiceAccountPassword
  }
}

// Values the deployment task maps into Web.config transforms (no secrets here).
output webUrlHost string = vm.outputs.fqdn
output vmName string = vm.outputs.vmName
output sqlServerFqdn string = sql.outputs.serverFqdn
output sqlDatabaseNames array = sql.outputs.databaseNames
output filesBasePath string = vm.outputs.shareUncPath
output filesServiceAccountUsername string = vm.outputs.shareServiceAccountName
output newItemQueuePath string = vm.outputs.queuePath
output keyVaultName string = keyVault.outputs.vaultName
output keyVaultUri string = keyVault.outputs.vaultUri
output appInsightsName string = monitoring.outputs.appInsightsName
