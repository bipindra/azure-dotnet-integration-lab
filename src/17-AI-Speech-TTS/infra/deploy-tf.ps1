# Terraform deployment script for 17-AI-Speech-TTS
param(
    [Parameter(Mandatory=$false)]
    [string]$Environment = "dev",
    [Parameter(Mandatory=$false)]
    [string]$Location = "eastus",
    [Parameter(Mandatory=$false)]
    [string]$Action = "apply"
)

$ErrorActionPreference = "Stop"
$projectName = "17-AI-Speech-TTS"

Write-Host "=== Azure Integration Lab - $projectName (Terraform) ===" -ForegroundColor Cyan
Write-Host "Environment: $Environment | Location: $Location | Action: $Action" -ForegroundColor Yellow

if ($Action -eq "destroy") {
    terraform destroy -auto-approve -var="environment=$Environment" -var="location=$Location" -var="project_name=$projectName"
    if ($LASTEXITCODE -ne 0) { exit 1 }
    exit 0
}

terraform init -upgrade
if ($LASTEXITCODE -ne 0) { exit 1 }

terraform apply -auto-approve -var="environment=$Environment" -var="location=$Location" -var="project_name=$projectName"
if ($LASTEXITCODE -ne 0) { exit 1 }

Write-Host "`n=== Outputs ===" -ForegroundColor Green
terraform output -json | ConvertFrom-Json | ForEach-Object { $_.PSObject.Properties } | ForEach-Object { Write-Host "$($_.Name): $($_.Value.value)" }
$endpoint = terraform output -raw endpoint 2>$null
$location = terraform output -raw location 2>$null
if ($endpoint) { Write-Host "`nSet in app: SPEECH__ENDPOINT=$endpoint SPEECH__REGION=$location" }
