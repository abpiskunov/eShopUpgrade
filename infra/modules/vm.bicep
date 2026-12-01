param location string
param namePrefix string
param tags object
param webSubnetId string
param workspaceId string
param vaultName string
param adminUsername string
@secure()
param adminPassword string
param vmSize string = 'Standard_D2s_v5'
@description('Local account FileService impersonates for the SMB share.')
param shareServiceAccountName string = 'eshopfiles'
@secure()
param shareServiceAccountPassword string
param shareName string = 'eShopFiles'
param queueName string = 'newitems'

var vmName = take('${namePrefix}-vm', 15)
var scriptB64 = loadFileAsBase64('../scripts/configure-vm.ps1')
// The script travels base64-encoded so the extension command needs no storage account; secrets stay in protectedSettings.
var command = 'powershell -ExecutionPolicy Bypass -Command "$s=[Text.Encoding]::UTF8.GetString([Convert]::FromBase64String(\'${scriptB64}\')); & ([scriptblock]::Create($s)) -ShareUser \'${shareServiceAccountName}\' -SharePassword \'${replace(shareServiceAccountPassword, '\'', '\'\'')}\' -ShareName \'${shareName}\' -QueueName \'${queueName}\'"'

resource pip 'Microsoft.Network/publicIPAddresses@2023-11-01' = {
  name: '${vmName}-pip'
  location: location
  tags: tags
  sku: { name: 'Standard' }
  properties: {
    publicIPAllocationMethod: 'Static'
    dnsSettings: {
      domainNameLabel: toLower('${namePrefix}-${uniqueString(resourceGroup().id)}')
    }
  }
}

resource nic 'Microsoft.Network/networkInterfaces@2023-11-01' = {
  name: '${vmName}-nic'
  location: location
  tags: tags
  properties: {
    ipConfigurations: [
      {
        name: 'ipconfig1'
        properties: {
          subnet: { id: webSubnetId }
          privateIPAllocationMethod: 'Dynamic'
          publicIPAddress: { id: pip.id }
        }
      }
    ]
  }
}

resource vm 'Microsoft.Compute/virtualMachines@2024-03-01' = {
  name: vmName
  location: location
  tags: tags
  identity: { type: 'SystemAssigned' }
  properties: {
    hardwareProfile: { vmSize: vmSize }
    osProfile: {
      computerName: vmName
      adminUsername: adminUsername
      adminPassword: adminPassword
      windowsConfiguration: {
        provisionVMAgent: true
        enableAutomaticUpdates: true
      }
    }
    storageProfile: {
      imageReference: {
        publisher: 'MicrosoftWindowsServer'
        offer: 'WindowsServer'
        sku: '2022-datacenter-azure-edition'
        version: 'latest'
      }
      osDisk: {
        createOption: 'FromImage'
        managedDisk: { storageAccountType: 'Premium_LRS' }
      }
    }
    networkProfile: {
      networkInterfaces: [ { id: nic.id } ]
    }
  }
}

resource configure 'Microsoft.Compute/virtualMachines/extensions@2024-03-01' = {
  parent: vm
  name: 'ConfigureIisMsmq'
  location: location
  tags: tags
  properties: {
    publisher: 'Microsoft.Compute'
    type: 'CustomScriptExtension'
    typeHandlerVersion: '1.10'
    autoUpgradeMinorVersion: true
    protectedSettings: {
      commandToExecute: command
    }
  }
}

resource monitorAgent 'Microsoft.Compute/virtualMachines/extensions@2024-03-01' = {
  parent: vm
  name: 'AzureMonitorWindowsAgent'
  location: location
  tags: tags
  dependsOn: [ configure ]
  properties: {
    publisher: 'Microsoft.Azure.Monitor'
    type: 'AzureMonitorWindowsAgent'
    typeHandlerVersion: '1.0'
    autoUpgradeMinorVersion: true
    enableAutomaticUpgrade: true
  }
}

resource dcr 'Microsoft.Insights/dataCollectionRules@2023-03-11' = {
  name: '${namePrefix}-dcr'
  location: location
  tags: tags
  kind: 'Windows'
  properties: {
    destinations: {
      logAnalytics: [ { name: 'law', workspaceResourceId: workspaceId } ]
    }
    dataSources: {
      windowsEventLogs: [
        {
          name: 'appAndSystemEvents'
          streams: [ 'Microsoft-Event' ]
          xPathQueries: [
            'Application!*[System[(Level=1 or Level=2 or Level=3)]]'
            'System!*[System[(Level=1 or Level=2)]]'
          ]
        }
      ]
      performanceCounters: [
        {
          name: 'basicPerf'
          streams: [ 'Microsoft-Perf' ]
          samplingFrequencyInSeconds: 60
          counterSpecifiers: [
            '\\Processor(_Total)\\% Processor Time'
            '\\Memory\\Available MBytes'
            '\\LogicalDisk(_Total)\\% Free Space'
          ]
        }
      ]
    }
    dataFlows: [
      {
        streams: [ 'Microsoft-Event', 'Microsoft-Perf' ]
        destinations: [ 'law' ]
      }
    ]
  }
}

resource dcrAssoc 'Microsoft.Insights/dataCollectionRuleAssociations@2023-03-11' = {
  name: 'vm-dcr'
  scope: vm
  properties: {
    dataCollectionRuleId: dcr.id
  }
}

resource vault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: vaultName
}

resource vmSecretsReader 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  scope: vault
  name: guid(vault.id, vm.id, 'secrets-user')
  properties: {
    // Key Vault Secrets User
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '4633458b-17de-408a-b874-0445c86b69e6')
    principalId: vm.identity.principalId
    principalType: 'ServicePrincipal'
  }
}

output vmName string = vm.name
output fqdn string = pip.properties.dnsSettings.fqdn
output shareUncPath string = '\\\\${vm.name}\\${shareName}'
output shareServiceAccountName string = shareServiceAccountName
output queuePath string = 'FormatName:DIRECT=OS:${vm.name}\\private$\\${queueName}'
