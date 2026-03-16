# 13-AI-OpenAI-Chat

## Purpose

Demonstrates **Azure OpenAI** chat completions using the Azure SDK and keyless auth. Covers:

- Non-streaming chat completion with system and user messages
- `DefaultAzureCredential` (local: Azure CLI; deployed: Managed Identity)
- Options pattern and structured logging

## Architecture

```mermaid
graph LR
    A[Console App] -->|DefaultAzureCredential| B[Entra ID]
    B -->|Token| C[Azure OpenAI]
    A -->|Chat API| C
```

## Prerequisites

- .NET 8+ SDK
- Azure CLI (`az login`)
- Azure subscription with Azure OpenAI allowed (check quotas)

## Setup

### 1. Deploy infrastructure

```powershell
cd src/13-AI-OpenAI-Chat/infra
.\deploy.ps1 -Environment dev -Location eastus
```

```bash
./deploy.sh dev eastus
```

Creates: resource group `rg-ailab-dev`, Azure OpenAI account `oai-ailab-<suffix>`, gpt-4o-mini deployment, RBAC (Cognitive Services User).

**Terraform alternative:** From `infra/`, run `./deploy-tf.sh dev eastus` (or `.\deploy-tf.ps1 -Environment dev -Location eastus`). Destroy with `./deploy-tf.sh dev eastus destroy`.

### 2. Configure app

Set endpoint and deployment name (no secrets required with keyless auth):

- **appsettings.json**: `AzureOpenAI:Endpoint`, `AzureOpenAI:ChatDeploymentName`
- **Environment**: `AZUREOPENAI__ENDPOINT`, `AZUREOPENAI__CHATDEPLOYMENTNAME`

Example endpoint: `https://oai-ailab-xxxxx.openai.azure.com`

### 3. Run locally

```bash
cd src/13-AI-OpenAI-Chat
dotnet run
```

## Smoke test

- Run `dotnet run`. Expected: one assistant reply printed (e.g. "Hello from Azure OpenAI" or similar). Exit code 0.

## Teardown

```powershell
.\deploy.ps1 -Environment dev -Action destroy
```

```bash
./deploy.sh dev eastus destroy
```

Or: `az group delete --name rg-ailab-dev --yes --no-wait`

## Troubleshooting

- **401/403**: Ensure `az login` and that your user has "Cognitive Services User" on the OpenAI resource.
- **Deployment not found**: Wait a few minutes after Bicep deploy; model deployment is asynchronous.
- **Quota**: Azure OpenAI may require quota approval in the portal for your subscription/region.

## Cost

- Pay per token (input/output). gpt-4o-mini is low cost. Use teardown when not needed.
