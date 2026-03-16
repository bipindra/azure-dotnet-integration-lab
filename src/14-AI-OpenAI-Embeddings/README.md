# 14-AI-OpenAI-Embeddings

## Purpose

Demonstrates **Azure OpenAI embeddings** with keyless auth: generate embeddings for text, print dimension and a sample. Uses `DefaultAzureCredential`, options pattern, and structured logging.

## Architecture

```mermaid
graph LR
    A[Console App] -->|DefaultAzureCredential| B[Entra ID]
    B -->|Token| C[Azure OpenAI]
    A -->|Embeddings API| C
```

## Prerequisites

- .NET 8+ SDK, Azure CLI (`az login`), Azure subscription (OpenAI quota if required).

## Setup

1. **Deploy**: From `src/14-AI-OpenAI-Embeddings/infra` run `.\deploy.ps1` or `./deploy.sh dev eastus`. Creates `rg-ailab-dev`, OpenAI account, text-embedding-3-small deployment, RBAC. **Terraform:** `./deploy-tf.sh dev eastus` (destroy: `./deploy-tf.sh dev eastus destroy`).
2. **Configure**: Set `AzureOpenAI:Endpoint` and `AzureOpenAI:EmbeddingsDeploymentName` (or env `AZUREOPENAI__ENDPOINT`, `AZUREOPENAI__EMBEDDINGSDEPLOYMENTNAME`).
3. **Run**: `dotnet run` from project folder.

## Smoke test

`dotnet run` prints embedding dimension and first five values of the first vector. Exit code 0.

## Teardown

`.\deploy.ps1 -Action destroy` or `./deploy.sh dev eastus destroy` (or `az group delete --name rg-ailab-dev --yes --no-wait`).

## Cost

Pay per token for embeddings. Use teardown when not needed.
