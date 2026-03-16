# 15-AI-Search-Vector

## Purpose

Demonstrates **Azure AI Search** vector search: create a vector index, index documents with mock 4-D vectors, run a vector query. Uses `DefaultAzureCredential`, options pattern, structured logging.

## Architecture

```mermaid
graph LR
    A[Console App] -->|DefaultAzureCredential| B[Entra ID]
    B -->|Token| C[Azure AI Search]
    A -->|Index and query| C
```

## Prerequisites

- .NET 8+ SDK, Azure CLI (`az login`), Azure subscription.

## Setup

1. **Deploy**: From `src/15-AI-Search-Vector/infra` run `.\deploy.ps1` or `./deploy.sh dev eastus`. Creates `rg-ailab-dev`, free-tier Search service, RBAC (Search Index Data Contributor). **Terraform:** `./deploy-tf.sh dev eastus` (destroy: `./deploy-tf.sh dev eastus destroy`).
2. **Configure**: Set `AzureAISearch:Endpoint` (e.g. `https://srch-ailab-xxxxx.search.windows.net`) and optionally `AzureAISearch:IndexName`.
3. **Run**: `dotnet run` from project folder.

## Smoke test

`dotnet run` creates index, indexes 2 docs, runs vector query and prints at least one result. Exit code 0.

## Teardown

`.\deploy.ps1 -Action destroy` or `./deploy.sh dev eastus destroy`.

## Cost

Free tier has limits; use teardown when not needed.
