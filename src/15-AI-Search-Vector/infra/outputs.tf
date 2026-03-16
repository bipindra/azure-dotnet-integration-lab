output "search_service_name" {
  description = "Name of the Azure AI Search service"
  value       = azurerm_search_service.search.name
}

output "endpoint" {
  description = "Azure AI Search endpoint"
  value       = "https://${azurerm_search_service.search.name}.search.windows.net"
}

output "resource_group_name" {
  description = "Resource group name"
  value       = azurerm_resource_group.rg.name
}
