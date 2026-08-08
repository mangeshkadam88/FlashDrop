param namePrefix string
param location string
param appInsightsConnectionString string
param serviceBusNamespaceName string

resource storage 'Microsoft.Storage/storageAccounts@2023-01-01' = {
  name: replace('${namePrefix}fnstg', '-', '')
  location: location
  sku: { name: 'Standard_LRS' }
  kind: 'StorageV2'
}

resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: '${namePrefix}-fn-plan'
  location: location
  sku: { name: 'Y1', tier: 'Dynamic' } // Consumption plan - scales to zero between drops, bursts on demand
}

resource functionApp 'Microsoft.Web/sites@2023-12-01' = {
  name: '${namePrefix}-reservation-worker'
  location: location
  kind: 'functionapp'
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    siteConfig: {
      appSettings: [
        { name: 'AzureWebJobsStorage', value: storage.properties.primaryEndpoints.blob }
        { name: 'FUNCTIONS_WORKER_RUNTIME', value: 'dotnet-isolated' }
        { name: 'FUNCTIONS_EXTENSION_VERSION', value: '~4' }
        { name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: appInsightsConnectionString }
        { name: 'ServiceBusConnectionString__fullyQualifiedNamespace', value: '${serviceBusNamespaceName}.servicebus.windows.net' }
      ]
    }
  }
}

output functionAppName string = functionApp.name
