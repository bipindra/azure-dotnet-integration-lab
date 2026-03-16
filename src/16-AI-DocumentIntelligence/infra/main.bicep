@description('The name of the project')
param projectName string = '16-AI-DocumentIntelligence'

@description('The environment name (dev, staging, prod)')
param environment string = 'dev'

@description('The Azure region to deploy resources')
param location string = resourceGroup().location

@description('Random suffix for unique resource names')
param nameSuffix string = uniqueString(resourceGroup().id)

var docIntelAccountName = 'di-ailab-${toLower(nameSuffix)}'
var currentUser = az.user()

resource docIntelAccount 'Microsoft.CognitiveServices/accounts@2024-10-01' = {
  name: docIntelAccountName
  location: location
  sku: { name: 'S0' }
  kind: 'FormRecognizer'
  properties: {
    customSubDomainName: docIntelAccountName
    publicNetworkAccess: 'Enabled'
  }
  tags: {
    Project: projectName
    Environment: environment
  }
}

resource roleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(docIntelAccount.id, 'CognitiveServicesUser', currentUser.objectId)
  scope: docIntelAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'a97b65f3-24c7-4388-baec-2e87135dc908')
    principalId: currentUser.objectId
    principalType: 'User'
  }
}

output docIntelAccountName string = docIntelAccount.name
output endpoint string = docIntelAccount.properties.endpoint
output resourceGroupName string = resourceGroup().name
