@description('The name of the project')
param projectName string = '14-AI-OpenAI-Embeddings'

@description('The environment name (dev, staging, prod)')
param environment string = 'dev'

@description('The Azure region to deploy resources')
param location string = resourceGroup().location

@description('Random suffix for unique resource names')
param nameSuffix string = uniqueString(resourceGroup().id)

var openAIAccountName = 'oai-ailab-emb-${toLower(nameSuffix)}'
var embeddingsDeploymentName = 'text-embedding-3-small'
var currentUser = az.user()

resource openAIAccount 'Microsoft.CognitiveServices/accounts@2024-10-01' = {
  name: openAIAccountName
  location: location
  sku: { name: 'S0' }
  kind: 'OpenAI'
  properties: {
    customSubDomainName: openAIAccountName
    publicNetworkAccess: 'Enabled'
  }
  tags: { Project: projectName; Environment: environment }
}

resource embeddingsDeployment 'Microsoft.CognitiveServices/accounts/deployments@2024-10-01' = {
  parent: openAIAccount
  name: embeddingsDeploymentName
  sku: { name: 'Standard'; capacity: 10 }
  properties: {
    model: {
      format: 'OpenAI'
      name: 'text-embedding-3-small'
      version: '1'
    }
  }
}

resource roleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(openAIAccount.id, 'CognitiveServicesUser', currentUser.objectId)
  scope: openAIAccount
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'a97b65f3-24c7-4388-baec-2e87135dc908')
    principalId: currentUser.objectId
    principalType: 'User'
  }
}

output openAIAccountName string = openAIAccount.name
output endpoint string = openAIAccount.properties.endpoint
output embeddingsDeploymentName string = embeddingsDeployment.name
output resourceGroupName string = resourceGroup().name
