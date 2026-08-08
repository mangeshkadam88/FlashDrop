param namePrefix string
param location string
param logAnalyticsWorkspaceId string
param appInsightsConnectionString string
@secure()
param sqlAdminPassword string

resource acr 'Microsoft.ContainerRegistry/registries@2023-11-01-preview' = {
  name: replace('${namePrefix}acr', '-', '')
  location: location
  sku: { name: 'Basic' }
}

resource sqlServer 'Microsoft.Sql/servers@2023-08-01-preview' = {
  name: '${namePrefix}-sql'
  location: location
  properties: {
    administratorLogin: 'flashdropadmin'
    administratorLoginPassword: sqlAdminPassword
  }
}

// One logical DB per service - each microservice owns its schema.
resource catalogDb 'Microsoft.Sql/servers/databases@2023-08-01-preview' = {
  parent: sqlServer
  name: 'CatalogDb'
  location: location
  sku: { name: 'Basic' }
}
resource inventoryDb 'Microsoft.Sql/servers/databases@2023-08-01-preview' = {
  parent: sqlServer
  name: 'InventoryDb'
  location: location
  sku: { name: 'Basic' }
}
resource orderDb 'Microsoft.Sql/servers/databases@2023-08-01-preview' = {
  parent: sqlServer
  name: 'OrderDb'
  location: location
  sku: { name: 'Basic' }
}

resource caEnv 'Microsoft.App/managedEnvironments@2024-03-01' = {
  name: '${namePrefix}-cae'
  location: location
  properties: {
    appLogsConfiguration: {
      destination: 'log-analytics'
      logAnalyticsConfiguration: { customerId: logAnalyticsWorkspaceId }
    }
  }
}

resource catalogApp 'Microsoft.App/containerApps@2024-03-01' = {
  name: '${namePrefix}-catalog'
  location: location
  properties: {
    managedEnvironmentId: caEnv.id
    configuration: {
      ingress: { external: false, targetPort: 8080 }
      registries: [{ server: acr.properties.loginServer, identity: 'system' }]
    }
    template: {
      containers: [{
        name: 'catalog-api'
        image: '${acr.properties.loginServer}/catalog-service:latest'
        env: [{ name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: appInsightsConnectionString }]
      }]
      // Traffic-spike relevant: scale on HTTP concurrency, not just CPU.
      scale: { minReplicas: 1, maxReplicas: 10 }
    }
  }
  identity: { type: 'SystemAssigned' }
}

resource inventoryApp 'Microsoft.App/containerApps@2024-03-01' = {
  name: '${namePrefix}-inventory'
  location: location
  properties: {
    managedEnvironmentId: caEnv.id
    configuration: {
      ingress: { external: false, targetPort: 8080 }
      registries: [{ server: acr.properties.loginServer, identity: 'system' }]
    }
    template: {
      containers: [{
        name: 'inventory-api'
        image: '${acr.properties.loginServer}/inventory-service:latest'
        env: [{ name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: appInsightsConnectionString }]
      }]
      scale: { minReplicas: 1, maxReplicas: 10 }
    }
  }
  identity: { type: 'SystemAssigned' }
}

resource orderApp 'Microsoft.App/containerApps@2024-03-01' = {
  name: '${namePrefix}-order'
  location: location
  properties: {
    managedEnvironmentId: caEnv.id
    configuration: {
      ingress: { external: false, targetPort: 8080 }
      registries: [{ server: acr.properties.loginServer, identity: 'system' }]
    }
    template: {
      containers: [{
        name: 'order-api'
        image: '${acr.properties.loginServer}/order-service:latest'
        env: [{ name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: appInsightsConnectionString }]
      }]
      scale: { minReplicas: 1, maxReplicas: 10 }
    }
  }
  identity: { type: 'SystemAssigned' }
}

output catalogServiceUrl string = catalogApp.properties.configuration.ingress.fqdn
output inventoryServiceUrl string = inventoryApp.properties.configuration.ingress.fqdn
output orderServiceUrl string = orderApp.properties.configuration.ingress.fqdn
