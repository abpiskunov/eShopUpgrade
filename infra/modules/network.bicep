@description('Azure region.')
param location string
@description('Resource name prefix.')
param namePrefix string
param tags object
@description('Address space of the VNet.')
param vnetAddressPrefix string = '10.20.0.0/16'
@description('Address prefix of the web subnet.')
param webSubnetPrefix string = '10.20.1.0/24'
@description('Source CIDR allowed to RDP to the VM. Empty disables the RDP rule (use Bastion/JIT instead).')
param rdpSourceAddressPrefix string = ''

var securityRules = concat([
  {
    name: 'Allow-HTTP-HTTPS-Inbound'
    properties: {
      priority: 100
      direction: 'Inbound'
      access: 'Allow'
      protocol: 'Tcp'
      sourcePortRange: '*'
      destinationPortRanges: [ '80', '443' ]
      sourceAddressPrefix: 'Internet'
      destinationAddressPrefix: '*'
    }
  }
  {
    name: 'Allow-SMB-VNet'
    properties: {
      priority: 110
      direction: 'Inbound'
      access: 'Allow'
      protocol: 'Tcp'
      sourcePortRange: '*'
      destinationPortRange: '445'
      sourceAddressPrefix: 'VirtualNetwork'
      destinationAddressPrefix: '*'
    }
  }
], empty(rdpSourceAddressPrefix) ? [] : [
  {
    name: 'Allow-RDP-Admin'
    properties: {
      priority: 200
      direction: 'Inbound'
      access: 'Allow'
      protocol: 'Tcp'
      sourcePortRange: '*'
      destinationPortRange: '3389'
      sourceAddressPrefix: rdpSourceAddressPrefix
      destinationAddressPrefix: '*'
    }
  }
])

resource nsg 'Microsoft.Network/networkSecurityGroups@2023-11-01' = {
  name: '${namePrefix}-nsg'
  location: location
  tags: tags
  properties: {
    securityRules: securityRules
  }
}

resource vnet 'Microsoft.Network/virtualNetworks@2023-11-01' = {
  name: '${namePrefix}-vnet'
  location: location
  tags: tags
  properties: {
    addressSpace: {
      addressPrefixes: [ vnetAddressPrefix ]
    }
    subnets: [
      {
        name: 'web'
        properties: {
          addressPrefix: webSubnetPrefix
          networkSecurityGroup: { id: nsg.id }
          // Service endpoints let Azure SQL and Key Vault accept traffic from this subnet only.
          serviceEndpoints: [
            { service: 'Microsoft.Sql' }
            { service: 'Microsoft.KeyVault' }
          ]
        }
      }
    ]
  }
}

output webSubnetId string = vnet.properties.subnets[0].id
