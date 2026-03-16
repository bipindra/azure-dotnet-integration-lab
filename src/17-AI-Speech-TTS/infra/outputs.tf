output "speech_account_name" {
  description = "Name of the Speech service account"
  value       = azurerm_cognitive_account.speech.name
}

output "endpoint" {
  description = "Speech service endpoint"
  value       = azurerm_cognitive_account.speech.endpoint
}

output "resource_group_name" {
  description = "Resource group name"
  value       = azurerm_resource_group.rg.name
}

output "location" {
  description = "Region (for SPEECH__REGION)"
  value       = azurerm_resource_group.rg.location
}
