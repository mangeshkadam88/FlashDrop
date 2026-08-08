// FlashDrop - core Azure infrastructure.
// Deploy: az deployment group create -g <rg> -f main.bicep -p main.parameters.json
targetScope = 'resourceGroup'

@description('Short name used as a resource-naming prefix, e.g. flashdrop-dev')
param namePrefix string
param location string = resourceGroup().location

@secure()
param sqlAdminPassword string

module monitoring 'modules/monitoring.bicep' = {
  name: 'monitoring'
  params: { namePrefix: namePrefix, location: location }
}

module serviceBus 'modules/servicebus.bicep' = {
  name: 'servicebus'
  params: { namePrefix: namePrefix, location: location }
}

module containerApps 'modules/containerapps.bicep' = {
  name: 'containerapps'
  params: {
    namePrefix: namePrefix
    location: location
    logAnalyticsWorkspaceId: monitoring.outputs.logAnalyticsWorkspaceId
    appInsightsConnectionString: monitoring.outputs.appInsightsConnectionString
    sqlAdminPassword: sqlAdminPassword
  }
}

module functionApp 'modules/functionapp.bicep' = {
  name: 'functionapp'
  params: {
    namePrefix: namePrefix
    location: location
    appInsightsConnectionString: monitoring.outputs.appInsightsConnectionString
    serviceBusNamespaceName: serviceBus.outputs.namespaceName
  }
}

module apim 'modules/apim.bicep' = {
  name: 'apim'
  params: {
    namePrefix: namePrefix
    location: location
    catalogServiceUrl: containerApps.outputs.catalogServiceUrl
    inventoryServiceUrl: containerApps.outputs.inventoryServiceUrl
    orderServiceUrl: containerApps.outputs.orderServiceUrl
  }
}

output apimGatewayUrl string = apim.outputs.gatewayUrl
output appInsightsConnectionString string = monitoring.outputs.appInsightsConnectionString
