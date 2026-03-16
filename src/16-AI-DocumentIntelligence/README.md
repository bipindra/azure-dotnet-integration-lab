# 16-AI-DocumentIntelligence

## Purpose

Demonstrates **Azure Document Intelligence** (formerly Form Recognizer) using the Azure SDK and keyless auth. Covers:

- Prebuilt Read model: extract text from a document (URL or file stream)
- Optional prebuilt Layout for structure
- `DefaultAzureCredential` (local: Azure CLI; deployed: Managed Identity)
- Options pattern and structured logging

## Architecture

```mermaid
graph LR
    A[Console App] -->|DefaultAzureCredential| B[Entra ID]
    B -->|Token| C[Document Intelligence]
    A -->|Analyze Document API| C
```

## Prerequisites

- .NET 8+ SDK
- Azure CLI (`az login`)
- Azure subscription with Document Intelligence / Form Recognizer available

## Setup

### 1. Deploy infrastructure

```powershell
cd src/16-AI-DocumentIntelligence/infra
.\deploy.ps1 -Environment dev -Location eastus
```

```bash
./deploy.sh dev eastus
```

Creates: resource group `rg-ailab-dev`, Document Intelligence resource `di-ailab-<suffix>`, RBAC (Cognitive Services User).

**Terraform alternative:** From `infra/`, run `./deploy-tf.sh dev eastus` (or `.\deploy-tf.ps1`). Destroy with `./deploy-tf.sh dev eastus destroy`.

### 2. Configure app

Set endpoint (no secrets required with keyless auth):

- **appsettings.json**: `DocumentIntelligence:Endpoint`
- **Environment**: `DOCUMENTINTELLIGENCE__ENDPOINT`

Example endpoint: `https://di-ailab-xxxxx.cognitiveservices.azure.com`

### 3. Run locally

```bash
cd src/16-AI-DocumentIntelligence
dotnet run
```

Optional: pass a document URL as first argument: `dotnet run "https://example.com/sample.pdf"`

## Smoke test

- Run `dotnet run`. Expected: document analyzed from default sample URL; first 500 characters of extracted text printed. Exit code 0.
- Or run with a PDF/image URL: `dotnet run "https://your-url/document.pdf"`

## Teardown

```powershell
.\deploy.ps1 -Environment dev -Action destroy
```

```bash
./deploy.sh dev eastus destroy
```

Or: `az group delete --name rg-ailab-dev --yes --no-wait`

## Troubleshooting

- **401/403**: Ensure `az login` and that your user has "Cognitive Services User" on the Document Intelligence resource.
- **Unsupported document**: Use a public URL to a PDF or image (JPEG, PNG); ensure the URL is accessible without auth.
- **Rate limits**: Document Intelligence has free tier limits; use teardown when not in use.

## Cost

Document Intelligence has a limited free tier (e.g. 500 pages/month). Beyond that, pay-per-page applies. Use smallest SKU and teardown to avoid ongoing cost.
