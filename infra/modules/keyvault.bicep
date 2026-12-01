param location string
param namePrefix string
param tags object
param webSubnetId string
param workspaceId string
@description('Optional object ID granted Key Vault Secrets Officer (e.g. the deployment operator).')
param operatorPrincipalId string = ''
param operatorPrincipalType string = 'User'
@secure()
param sqlAdminPassword string
@secure()
param vmAdminPassword string
@secure()
param shareServicePassword string
@secure()
@description('Optional; secret is skipped when empty.')
param weatherApiKey string = ''
param appInsightsInstrumentationKey string

var vaultName = take('${namePrefix}-kv-${uniqueString(resourceGroup().id)}', 24)

resource vault 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: vaultName
  location: location
  tags: tags
  properties: {
    tenantId: subscription().tenantId
    sku: { family: 'A', name: 'standard' }
    enableRbacAuthorization: true
    enableSoftDelete: true
    softDeleteRetentionInDays: 90
    enablePurgeProtection: true
    networkAcls: {
      defaultAction: 'Deny'
      bypass: 'AzureServices'
      virtualNetworkRules: [ { id: webSubnetId } ]
    }
  }
}

resource sqlSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: vault
  name: 'sql-admin-password'
  properties: { value: sqlAdminPassword }
}

resource vmSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: vault
  name: 'vm-admin-password'
  properties: { value: vmAdminPassword }
}

resource shareSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: vault
  name: 'files-service-account-password'
  properties: { value: shareServicePassword }
}

resource aiSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: vault
  name: 'appinsights-instrumentation-key'
  properties: { value: appInsightsInstrumentationKey }
}

resource weatherSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = if (!empty(weatherApiKey)) {
  parent: vault
  name: 'weather-api-key'
  properties: { value: weatherApiKey }
}

resource officer 'Microsoft.Authorization/roleAssignments@2022-04-01' = if (!empty(operatorPrincipalId)) {
  scope: vault
  name: guid(vault.id, operatorPrincipalId, 'officer')
  properties: {
    // Key Vault Secrets Officer
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'b86a8fe4-44ce-4948-aee5-eccb2c155cd7')
    principalId: operatorPrincipalId
    principalType: operatorPrincipalType
  }
}

resource diag 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: 'to-law'
  scope: vault
  properties: {
    workspaceId: workspaceId
    logs: [
      { categoryGroup: 'audit', enabled: true }
    ]
  }
}

output vaultName string = vault.name
output vaultUri string = vault.properties.vaultUri
output vaultId string = vault.id

