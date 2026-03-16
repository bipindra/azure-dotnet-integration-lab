data "azuread_client_config" "current" {}

data "azurerm_client_config" "current" {}

locals {
  resource_group_name = "rg-ailab-${var.environment}"
  name_suffix         = substr(md5("${data.azurerm_client_config.current.subscription_id}-${local.resource_group_name}"), 0, 8)
  search_service_name = "srch-ailab-${local.name_suffix}"
  search_index_data_contributor_role_id = "1407120a-92aa-4202-b7e9-c0e197c71c8f"
}

resource "azurerm_resource_group" "rg" {
  name     = local.resource_group_name
  location = var.location
  tags = {
    Project     = var.project_name
    Environment = var.environment
  }
}

resource "azurerm_search_service" "search" {
  name                = local.search_service_name
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  sku                 = "free"
  replica_count       = 1
  partition_count     = 1
  tags = {
    Project     = var.project_name
    Environment = var.environment
  }
}

resource "azurerm_role_assignment" "search_index_data_contributor" {
  scope                = azurerm_search_service.search.id
  role_definition_id   = "/subscriptions/${data.azurerm_client_config.current.subscription_id}/providers/Microsoft.Authorization/roleDefinitions/${local.search_index_data_contributor_role_id}"
  principal_id         = data.azuread_client_config.current.object_id
  principal_type       = "User"
}
