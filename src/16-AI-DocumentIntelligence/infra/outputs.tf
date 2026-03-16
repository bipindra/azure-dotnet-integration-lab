output "doc_intel_account_name" {
  description = "Name of the Document Intelligence account"
  value       = azurerm_cognitive_account.doc_intel.name
}

output "endpoint" {
  description = "Document Intelligence endpoint"
  value       = azurerm_cognitive_account.doc_intel.endpoint
}

output "resource_group_name" {
  description = "Resource group name"
  value       = azurerm_resource_group.rg.name
}
