@description('The name of the project')
param projectName string = '18-AI-Vision-ImageAnalysis'

@description('The environment name (dev, staging, prod)')
param environment string = 'dev'

@description('The Azure region to deploy resources')
param location string = resourceGroup().location

@description('Random suffix for unique resource names')
param nameSuffix string = uniqueString(resourceGroup().id)

var visionAccountName = 'cv-ailab-${toLower(nameSuffix)}'
var currentUser = az.user()

resource visionAccount 'Microsoft.CognitiveServices/accounts@2024-10-01' = {
  name: visionAccountName
  location: location
  sku: { name: 'S0' }
  kind: 'ComputerVision'
  properties: {
    customSubDomainName: visionAccountName
    publicNetworkAccess: 'Enabled'
  }
  tags: {
    Project: projectName
    Environment: environment
  }
}

resource roleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(visionAccount.id, 'CognitiveServicesUser', currentUser.objectId)
  scope: visionAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'a97b65f3-24c7-4388-baec-2e87135dc908')
    principalId: currentUser.objectId
    principalType: 'User'
  }
}

output visionAccountName string = visionAccount.name
output endpoint string = visionAccount.properties.endpoint
output resourceGroupName string = resourceGroup().name
