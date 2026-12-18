param location string
param namePrefix string
param tags object
param administratorLogin string
@secure()
param administratorPassword string
@description('Subnet allowed to reach the server through a VNet rule.')
param webSubnetId string
@description('Log Analytics workspace for SQL audit/diagnostics.')
param workspaceId string
@description('Database names; the app uses two EF6 contexts (catalog and identity).')
param databaseNames array = [
  'Microsoft.eShopOnContainers.Services.CatalogDb'
  'Microsoft.eShopOnContainers.Services.IdentityDb'
]
param databaseSkuName string = 'S0'

var serverName = toLower('${namePrefix}-sql-${uniqueString(resourceGroup().id)}')

resource server 'Microsoft.Sql/servers@2023-08-01-preview' = {
  name: serverName
  location: location
  tags: tags
  properties: {
    administratorLogin: administratorLogin
    administratorLoginPassword: administratorPassword
    minimalTlsVersion: '1.2'
    // Required for the service-endpoint VNet rule; the firewall otherwise denies all.
    publicNetworkAccess: 'Enabled'
  }
}

resource vnetRule 'Microsoft.Sql/servers/virtualNetworkRules@2023-08-01-preview' = {
  parent: server
  name: 'web-subnet'
  properties: {
    virtualNetworkSubnetId: webSubnetId
  }
}

resource databases 'Microsoft.Sql/servers/databases@2023-08-01-preview' = [for name in databaseNames: {
  parent: server
  name: name
  location: location
  tags: tags
  sku: { name: databaseSkuName }
}]

resource auditing 'Microsoft.Sql/servers/auditingSettings@2023-08-01-preview' = {
  parent: server
  name: 'default'
  properties: {
    state: 'Enabled'
    isAzureMonitorTargetEnabled: true
  }
}

resource masterDb 'Microsoft.Sql/servers/databases@2023-08-01-preview' existing = {
  parent: server
  name: 'master'
}

resource diag 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: 'to-law'
  scope: masterDb
  properties: {
    workspaceId: workspaceId
    logs: [
      { category: 'SQLSecurityAuditEvents', enabled: true }
    ]
  }
}

output serverName string = server.name
output serverFqdn string = server.properties.fullyQualifiedDomainName
output databaseNames array = databaseNames
