output "vision_account_name" {
  description = "Name of the Computer Vision account"
  value       = azurerm_cognitive_account.vision.name
}

output "endpoint" {
  description = "Computer Vision endpoint"
  value       = azurerm_cognitive_account.vision.endpoint
}

output "resource_group_name" {
  description = "Resource group name"
  value       = azurerm_resource_group.rg.name
}
