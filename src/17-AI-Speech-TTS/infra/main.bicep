@description('The name of the project')
param projectName string = '17-AI-Speech-TTS'

@description('The environment name (dev, staging, prod)')
param environment string = 'dev'

@description('The Azure region to deploy resources')
param location string = resourceGroup().location

@description('Random suffix for unique resource names')
param nameSuffix string = uniqueString(resourceGroup().id)

var speechAccountName = 'sp-ailab-${toLower(nameSuffix)}'
var currentUser = az.user()

resource speechAccount 'Microsoft.CognitiveServices/accounts@2024-10-01' = {
  name: speechAccountName
  location: location
  sku: { name: 'S0' }
  kind: 'Speech'
  properties: {
    customSubDomainName: speechAccountName
    publicNetworkAccess: 'Enabled'
  }
  tags: {
    Project: projectName
    Environment: environment
  }
}

resource roleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(speechAccount.id, 'CognitiveServicesUser', currentUser.objectId)
  scope: speechAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'a97b65f3-24c7-4388-baec-2e87135dc908')
    principalId: currentUser.objectId
    principalType: 'User'
  }
}

output speechAccountName string = speechAccount.name
output endpoint string = speechAccount.properties.endpoint
output resourceGroupName string = resourceGroup().name
