param namePrefix string
param location string
param catalogServiceUrl string
param inventoryServiceUrl string
param orderServiceUrl string

// Consumption tier keeps this cheap for a demo; use Standard/Premium
// for production SLAs and VNet integration.
resource apim 'Microsoft.ApiManagement/service@2023-05-01-preview' = {
  name: '${namePrefix}-apim'
  location: location
  sku: { name: 'Consumption', capacity: 0 }
  properties: {
    publisherEmail: 'demo@flashdrop.example'
    publisherName: 'FlashDrop Demo'
  }
}

resource ordersApi 'Microsoft.ApiManagement/service/apis@2023-05-01-preview' = {
  parent: apim
  name: 'orders-api'
  properties: {
    displayName: 'Orders API'
    path: 'orders'
    protocols: ['https']
    serviceUrl: 'https://${orderServiceUrl}'
  }
}

// Rate-limit policy is exactly the artifact you'll show flipping live
// during the demo when the traffic spike hits.
resource throttlePolicy 'Microsoft.ApiManagement/service/apis/policies@2023-05-01-preview' = {
  parent: ordersApi
  name: 'policy'
  properties: {
    format: 'xml'
    value: '''
<policies>
  <inbound>
    <base />
    <rate-limit-by-key calls="5" renewal-period="1" counter-key="@(context.Request.IpAddress)" />
  </inbound>
</policies>
'''
  }
}

output gatewayUrl string = apim.properties.gatewayUrl
