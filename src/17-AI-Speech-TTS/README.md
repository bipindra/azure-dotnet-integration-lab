# 17-AI-Speech-TTS

## Purpose

Demonstrates **Azure AI Speech** text-to-speech (TTS) using the Speech SDK and keyless auth. Covers:

- Synthesize a short sentence to a WAV file (e.g. `output.wav`)
- Token-based auth via `DefaultAzureCredential` (Azure CLI locally; Managed Identity when deployed)
- Options pattern and structured logging

## Architecture

```mermaid
graph LR
    A[Console App] -->|DefaultAzureCredential| B[Entra ID]
    B -->|Token| C[Azure AI Speech]
    A -->|TTS API| C
```

## Prerequisites

- .NET 8+ SDK
- Azure CLI (`az login`)
- Azure subscription with Speech service available

## Setup

### 1. Deploy infrastructure

```powershell
cd src/17-AI-Speech-TTS/infra
.\deploy.ps1 -Environment dev -Location eastus
```

```bash
./deploy.sh dev eastus
```

Creates: resource group `rg-ailab-dev`, Speech resource `sp-ailab-<suffix>`, RBAC (Cognitive Services User).

**Terraform alternative:** From `infra/`, run `./deploy-tf.sh dev eastus` (or `.\deploy-tf.ps1`). Destroy with `./deploy-tf.sh dev eastus destroy`.

### 2. Configure app

Set endpoint and region (no secrets with token auth):

- **appsettings.json**: `Speech:Endpoint`, `Speech:Region`
- **Environment**: `SPEECH__ENDPOINT`, `SPEECH__REGION`

Example: Endpoint `https://sp-ailab-xxxxx.cognitiveservices.azure.com`, Region `eastus`.

### 3. Run locally

```bash
cd src/17-AI-Speech-TTS
dotnet run
```

## Smoke test

- Run `dotnet run`. Expected: `output.wav` is created in the project directory and the app exits with code 0. You can play the file to hear the synthesized speech.

## Teardown

```powershell
.\deploy.ps1 -Environment dev -Action destroy
```

```bash
./deploy.sh dev eastus destroy
```

Or: `az group delete --name rg-ailab-dev --yes --no-wait`

## Troubleshooting

- **401/403**: Ensure `az login` and that your user has "Cognitive Services User" on the Speech resource. For Entra (token) auth, the Speech resource must support it (single-service Speech resource).
- **Token**: The app uses a single token at synthesis time; for long-running scenarios consider refreshing the token.
- **Voice**: Default voice is `en-US-JennyNeural`; change in code if needed.

## Cost

Speech has a free tier (e.g. 0.5M characters/month TTS). Beyond that, pay-per-use applies. Use teardown when not in use.
