# PowerShell deployment script for 14-AI-OpenAI-Embeddings
param([string]$Environment = "dev", [string]$Location = "eastus", [string]$Action = "deploy")
$ErrorActionPreference = "Stop"
$projectName = "14-AI-OpenAI-Embeddings"
$resourceGroupName = "rg-ailab-$Environment"
$bicepFile = Join-Path $PSScriptRoot "main.bicep"
Write-Host "=== Azure Integration Lab - $projectName ===" -ForegroundColor Cyan
if ($Action -eq "destroy") { az group delete --name $resourceGroupName --yes --no-wait; exit 0 }
az account show 2>$null | Out-Null; if (-not $?) { Write-Host "Run 'az login'"; exit 1 }
az group create --name $resourceGroupName --location $Location --output none
$deploymentName = "deploy-$projectName-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
az deployment group create --resource-group $resourceGroupName --name $deploymentName --template-file $bicepFile --parameters projectName=$projectName environment=$Environment location=$Location
$outputs = az deployment group show --resource-group $resourceGroupName --name $deploymentName --query properties.outputs -o json | ConvertFrom-Json
Write-Host "Endpoint: $($outputs.endpoint.value) | EmbeddingsDeploymentName: $($outputs.embeddingsDeploymentName.value)"
