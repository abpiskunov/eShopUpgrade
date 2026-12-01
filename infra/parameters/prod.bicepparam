using '../main.bicep'

param environmentName = 'prod'
param location = 'westeurope'
param vmSize = 'Standard_D4s_v5'
param sqlDatabaseSkuName = 'S2'
param logRetentionInDays = 90
param rdpSourceAddressPrefix = ''

// Secrets come from the environment at deploy time; nothing is committed.
param vmAdminPassword = readEnvironmentVariable('ESHOP_VM_ADMIN_PASSWORD', '')
param sqlAdministratorPassword = readEnvironmentVariable('ESHOP_SQL_ADMIN_PASSWORD', '')
param shareServiceAccountPassword = readEnvironmentVariable('ESHOP_FILES_PASSWORD', '')
param weatherApiKey = readEnvironmentVariable('ESHOP_WEATHER_API_KEY', '')
