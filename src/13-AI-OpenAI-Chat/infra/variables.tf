variable "project_name" {
  description = "The name of the project"
  type        = string
  default     = "13-AI-OpenAI-Chat"
}

variable "environment" {
  description = "The environment name (dev, staging, prod)"
  type        = string
  default     = "dev"
}

variable "location" {
  description = "The Azure region to deploy resources"
  type        = string
  default     = "eastus"
}
