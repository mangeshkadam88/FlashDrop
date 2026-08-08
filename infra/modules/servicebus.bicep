param namePrefix string
param location string

// Standard tier: needed for topics/subscriptions (pub/sub), which is
// what lets multiple future consumers subscribe to the same events
// without OrderService knowing who's listening.
resource sbNamespace 'Microsoft.ServiceBus/namespaces@2023-01-01-preview' = {
  name: '${namePrefix}-sb'
  location: location
  sku: { name: 'Standard', tier: 'Standard' }
}

resource eventsTopic 'Microsoft.ServiceBus/namespaces/topics@2023-01-01-preview' = {
  parent: sbNamespace
  name: 'flashdrop-events'
  properties: { defaultMessageTimeToLive: 'P1D' }
}

resource orderPlacedSubscription 'Microsoft.ServiceBus/namespaces/topics/subscriptions@2023-01-01-preview' = {
  parent: eventsTopic
  name: 'orderplaced-subscription'
  properties: { maxDeliveryCount: 5, lockDuration: 'PT1M' }
}

resource orderPlacedFilter 'Microsoft.ServiceBus/namespaces/topics/subscriptions/rules@2023-01-01-preview' = {
  parent: orderPlacedSubscription
  name: 'OrderPlacedOnly'
  properties: {
    filterType: 'CorrelationFilter'
    correlationFilter: { subject: 'OrderPlacedIntegrationEvent' }
  }
}

output namespaceName string = sbNamespace.name
