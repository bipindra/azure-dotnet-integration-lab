@description('The name of the project')
param projectName string = '15-AI-Search-Vector'

@description('The environment name (dev, staging, prod)')
param environment string = 'dev'

@description('The Azure region to deploy resources')
param location string = resourceGroup().location

@description('Random suffix for unique resource names')
param nameSuffix string = uniqueString(resourceGroup().id)

var searchServiceName = 'srch-ailab-${toLower(nameSuffix)}'
var currentUser = az.user()

resource searchService 'Microsoft.Search/searchServices@2024-06-01-preview' = {
  name: searchServiceName
  location: location
  sku: {
    name: 'free'
  }
  properties: {
    replicaCount: 1
    partitionCount: 1
    hostingMode: 'default'
    publicNetworkAccess: 'enabled'
  }
  tags: { Project: projectName; Environment: environment }
}

resource roleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(searchService.id, 'SearchIndexDataContributor', currentUser.objectId)
  scope: searchService
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '1407120a-92aa-4202-b7e9-c0e197c71c8f')
    principalId: currentUser.objectId
    principalType: 'User'
  }
}

output searchServiceName string = searchService.name
output endpoint string = 'https://${searchService.name}.search.windows.net'
output resourceGroupName string = resourceGroup().name
