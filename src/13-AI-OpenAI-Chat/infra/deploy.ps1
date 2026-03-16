# PowerShell deployment script for 13-AI-OpenAI-Chat
param(
    [Parameter(Mandatory=$false)]
    [string]$Environment = "dev",
    [Parameter(Mandatory=$false)]
    [string]$Location = "eastus",
    [Parameter(Mandatory=$false)]
    [string]$Action = "deploy"
)

$ErrorActionPreference = "Stop"
$projectName = "13-AI-OpenAI-Chat"
$resourceGroupName = "rg-ailab-$Environment"
$bicepFile = Join-Path $PSScriptRoot "main.bicep"

Write-Host "=== Azure Integration Lab - $projectName ===" -ForegroundColor Cyan
Write-Host "Environment: $Environment | Location: $Location | Action: $Action" -ForegroundColor Yellow

if ($Action -eq "destroy") {
    az group delete --name $resourceGroupName --yes --no-wait
    Write-Host "Resource group deletion initiated." -ForegroundColor Green
    exit 0
}

if (-not (az account show 2>$null)) {
    Write-Host "Not logged in. Run 'az login'" -ForegroundColor Red
    exit 1
}

az group create --name $resourceGroupName --location $Location --output none
$deploymentName = "deploy-$projectName-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
az deployment group create --resource-group $resourceGroupName --name $deploymentName --template-file $bicepFile --parameters projectName=$projectName environment=$Environment location=$Location

if ($LASTEXITCODE -ne 0) { exit 1 }

$outputs = az deployment group show --resource-group $resourceGroupName --name $deploymentName --query properties.outputs -o json | ConvertFrom-Json
Write-Host "`n=== Outputs ===" -ForegroundColor Green
Write-Host "Endpoint: $($outputs.endpoint.value)"
Write-Host "ChatDeploymentName: $($outputs.chatDeploymentName.value)"
Write-Host "`nSet in app: AZUREOPENAI__ENDPOINT=$($outputs.endpoint.value) | AZUREOPENAI__CHATDEPLOYMENTNAME=$($outputs.chatDeploymentName.value)"
