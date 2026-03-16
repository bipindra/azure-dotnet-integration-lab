#!/bin/bash
# Terraform deployment script for 14-AI-OpenAI-Embeddings
set -e
ENVIRONMENT="${1:-dev}"
LOCATION="${2:-eastus}"
ACTION="${3:-apply}"
PROJECT_NAME="14-AI-OpenAI-Embeddings"

echo "=== Azure Integration Lab - ${PROJECT_NAME} (Terraform) ==="
echo "Environment: ${ENVIRONMENT} | Location: ${LOCATION} | Action: ${ACTION}"

if [ "$ACTION" = "destroy" ]; then
  terraform destroy -auto-approve -var="environment=${ENVIRONMENT}" -var="location=${LOCATION}" -var="project_name=${PROJECT_NAME}"
  exit 0
fi

terraform init -upgrade
terraform apply -auto-approve -var="environment=${ENVIRONMENT}" -var="location=${LOCATION}" -var="project_name=${PROJECT_NAME}"

echo ""
echo "=== Outputs ==="
terraform output
ENDPOINT=$(terraform output -raw endpoint 2>/dev/null || true)
DEPLOY=$(terraform output -raw embeddings_deployment_name 2>/dev/null || true)
[ -n "$ENDPOINT" ] && echo "Set: export AZUREOPENAI__ENDPOINT=${ENDPOINT} AZUREOPENAI__EMBEDDINGSDEPLOYMENTNAME=${DEPLOY}"
