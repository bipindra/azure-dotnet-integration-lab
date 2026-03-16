#!/bin/bash
set -e
ENVIRONMENT="${1:-dev}"
LOCATION="${2:-eastus}"
ACTION="${3:-deploy}"
PROJECT_NAME="13-AI-OpenAI-Chat"
RESOURCE_GROUP_NAME="rg-ailab-${ENVIRONMENT}"
BICEP_FILE="$(dirname "$0")/main.bicep"

echo "=== Azure Integration Lab - ${PROJECT_NAME} ==="
echo "Environment: ${ENVIRONMENT} | Location: ${LOCATION} | Action: ${ACTION}"

if [ "$ACTION" = "destroy" ]; then
  az group delete --name "$RESOURCE_GROUP_NAME" --yes --no-wait
  echo "Resource group deletion initiated."
  exit 0
fi

az account show || { echo "Run 'az login'"; exit 1; }
az group create --name "$RESOURCE_GROUP_NAME" --location "$LOCATION" --output none
DEPLOYMENT_NAME="deploy-${PROJECT_NAME}-$(date +%Y%m%d-%H%M%S)"
az deployment group create --resource-group "$RESOURCE_GROUP_NAME" --name "$DEPLOYMENT_NAME" --template-file "$BICEP_FILE" --parameters projectName="$PROJECT_NAME" environment="$ENVIRONMENT" location="$LOCATION"

echo ""
echo "=== Outputs ==="
az deployment group show --resource-group "$RESOURCE_GROUP_NAME" --name "$DEPLOYMENT_NAME" --query 'properties.outputs' -o table
ENDPOINT=$(az deployment group show --resource-group "$RESOURCE_GROUP_NAME" --name "$DEPLOYMENT_NAME" --query 'properties.outputs.endpoint.value' -o tsv)
DEPLOY=$(az deployment group show --resource-group "$RESOURCE_GROUP_NAME" --name "$DEPLOYMENT_NAME" --query 'properties.outputs.chatDeploymentName.value' -o tsv)
echo "Set: export AZUREOPENAI__ENDPOINT=${ENDPOINT} AZUREOPENAI__CHATDEPLOYMENTNAME=${DEPLOY}"
