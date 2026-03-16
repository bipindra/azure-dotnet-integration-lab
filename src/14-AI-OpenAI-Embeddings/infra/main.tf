data "azuread_client_config" "current" {}

data "azurerm_client_config" "current" {}

locals {
  resource_group_name = "rg-ailab-${var.environment}"
  name_suffix         = substr(md5("${data.azurerm_client_config.current.subscription_id}-${local.resource_group_name}"), 0, 8)
  openai_account_name = "oai-ailab-emb-${local.name_suffix}"
  embeddings_deployment_name = "text-embedding-3-small"
  cognitive_services_user_role_id = "a97b65f3-24c7-4388-baec-2e87135dc908"
}

resource "azurerm_resource_group" "rg" {
  name     = local.resource_group_name
  location = var.location
  tags = {
    Project     = var.project_name
    Environment = var.environment
  }
}

resource "azurerm_cognitive_account" "openai" {
  name                = local.openai_account_name
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  kind                = "OpenAI"
  sku_name            = "S0"
  custom_subdomain_name = local.openai_account_name
  public_network_access_enabled = true
  tags = {
    Project     = var.project_name
    Environment = var.environment
  }
}

resource "azurerm_cognitive_deployment" "embeddings" {
  name                 = local.embeddings_deployment_name
  cognitive_account_id = azurerm_cognitive_account.openai.id

  model {
    format  = "OpenAI"
    name    = "text-embedding-3-small"
    version = "1"
  }

  scale {
    type     = "Standard"
    capacity = 10
  }
}

resource "azurerm_role_assignment" "cognitive_services_user" {
  scope                = azurerm_cognitive_account.openai.id
  role_definition_id   = "/subscriptions/${data.azurerm_client_config.current.subscription_id}/providers/Microsoft.Authorization/roleDefinitions/${local.cognitive_services_user_role_id}"
  principal_id         = data.azuread_client_config.current.object_id
  principal_type       = "User"
}
