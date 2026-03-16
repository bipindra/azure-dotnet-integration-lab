# 18-AI-Vision-ImageAnalysis

## Purpose

Demonstrates **Azure AI Vision** Image Analysis using the Azure SDK and keyless auth. Covers:

- Analyze an image from a URL: tags and caption (description)
- `DefaultAzureCredential` (local: Azure CLI; deployed: Managed Identity)
- Options pattern and structured logging

## Architecture

```mermaid
graph LR
    A[Console App] -->|DefaultAzureCredential| B[Entra ID]
    B -->|Token| C[Azure AI Vision]
    A -->|Image Analysis API| C
```

## Prerequisites

- .NET 8+ SDK
- Azure CLI (`az login`)
- Azure subscription with Computer Vision / Azure AI Vision available

## Setup

### 1. Deploy infrastructure

```powershell
cd src/18-AI-Vision-ImageAnalysis/infra
.\deploy.ps1 -Environment dev -Location eastus
```

```bash
./deploy.sh dev eastus
```

Creates: resource group `rg-ailab-dev`, Computer Vision resource `cv-ailab-<suffix>`, RBAC (Cognitive Services User).

**Terraform alternative:** From `infra/`, run `./deploy-tf.sh dev eastus` (or `.\deploy-tf.ps1`). Destroy with `./deploy-tf.sh dev eastus destroy`.

### 2. Configure app

Set endpoint (no secrets with keyless auth):

- **appsettings.json**: `Vision:Endpoint`
- **Environment**: `VISION__ENDPOINT`

Example: `https://cv-ailab-xxxxx.cognitiveservices.azure.com`

### 3. Run locally

```bash
cd src/18-AI-Vision-ImageAnalysis
dotnet run
```

Optional: pass an image URL as first argument: `dotnet run "https://example.com/image.jpg"`

## Smoke test

- Run `dotnet run`. Expected: image analyzed from default sample URL; caption and tags printed. Exit code 0.

## Teardown

```powershell
.\deploy.ps1 -Environment dev -Action destroy
```

```bash
./deploy.sh dev eastus destroy
```

Or: `az group delete --name rg-ailab-dev --yes --no-wait`

## Troubleshooting

- **401/403**: Ensure `az login` and that your user has "Cognitive Services User" on the Vision resource.
- **Unsupported image**: Use a public URL to a JPEG/PNG; ensure the URL is accessible without auth.
- **Rate limits**: Vision has a free tier; use teardown when not in use.

## Cost

Azure AI Vision has a limited free tier. Beyond that, pay-per-transaction applies. Use teardown to avoid ongoing cost.
