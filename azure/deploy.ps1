# Azure Container Apps Deployment Script for Navy Asset Manager
# Prerequisites: Azure CLI installed and logged in (az login)

param(
    [Parameter(Mandatory=$false)]
    [string]$ResourceGroup = "navy-asset-manager-rg",
    
    [Parameter(Mandatory=$false)]
    [string]$Location = "eastus",
    
    [Parameter(Mandatory=$false)]
    [string]$Environment = "navy-asset-env",
    
    [Parameter(Mandatory=$false)]
    [string]$AcrName = "n125fcgdqwuhhvd11`67fvq8uih1v66gh"
)

$ErrorActionPreference = "Stop"

Write-Host "=== Navy Asset Manager Azure Deployment ===" -ForegroundColor Cyan

# Step 1: Create Resource Group
Write-Host "`n[1/7] Creating Resource Group..." -ForegroundColor Yellow
az group create --name $ResourceGroup --location $Location

# Step 2: Create Azure Container Registry
Write-Host "`n[2/7] Creating Azure Container Registry..." -ForegroundColor Yellow
$acrExists = $null
try {
    $acrExists = az acr show --name $AcrName --resource-group $ResourceGroup 2>&1
} catch {
    $acrExists = $null
}
if (-not $acrExists -or $acrExists -like "*ResourceNotFound*" -or $LASTEXITCODE -ne 0) {
    Write-Host "Creating new ACR: $AcrName" -ForegroundColor Cyan
    az acr create --resource-group $ResourceGroup --name $AcrName --sku Basic --admin-enabled true
    if ($LASTEXITCODE -ne 0) {
        Write-Host "ERROR: Failed to create ACR. The name '$AcrName' may already be taken globally. Try a unique name." -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "ACR already exists: $AcrName" -ForegroundColor Green
}

# Get ACR credentials
$acrLoginServer = az acr show --name $AcrName --resource-group $ResourceGroup --query loginServer -o tsv
$acrUsername = az acr credential show --name $AcrName --resource-group $ResourceGroup --query username -o tsv
$acrPassword = az acr credential show --name $AcrName --resource-group $ResourceGroup --query "passwords[0].value" -o tsv

Write-Host "ACR Login Server: $acrLoginServer" -ForegroundColor Green

# Step 3: Build and push Docker images to ACR
Write-Host "`n[3/7] Building and pushing Docker images to ACR..." -ForegroundColor Yellow

# Login to ACR
az acr login --name $AcrName

# Build and push backend image
Write-Host "Building backend image..." -ForegroundColor Cyan
docker build -t "${acrLoginServer}/navy-backend:latest" -f backend/Dockerfile .
docker push "${acrLoginServer}/navy-backend:latest"

# Build and push proxy image
Write-Host "Building proxy image..." -ForegroundColor Cyan
docker build -t "${acrLoginServer}/navy-proxy:latest" -f proxy/Dockerfile .
docker push "${acrLoginServer}/navy-proxy:latest"

# Step 4: Create Container Apps Environment
Write-Host "`n[4/7] Creating Container Apps Environment..." -ForegroundColor Yellow
$envExists = az containerapp env show --name $Environment --resource-group $ResourceGroup 2>$null
if (-not $envExists) {
    az containerapp env create `
        --name $Environment `
        --resource-group $ResourceGroup `
        --location $Location
}

# Step 5: Deploy Backend Container App
Write-Host "`n[5/7] Deploying Backend Container App..." -ForegroundColor Yellow
az containerapp create `
    --name navy-backend `
    --resource-group $ResourceGroup `
    --environment $Environment `
    --image "${acrLoginServer}/navy-backend:latest" `
    --target-port 5000 `
    --ingress internal `
    --min-replicas 1 `
    --max-replicas 3 `
    --cpu 0.5 `
    --memory 1.0Gi `
    --registry-server $acrLoginServer `
    --registry-username $acrUsername `
    --registry-password $acrPassword `
    --env-vars "ASPNETCORE_ENVIRONMENT=Production"

# Get backend FQDN for internal communication
$backendFqdn = az containerapp show --name navy-backend --resource-group $ResourceGroup --query "properties.configuration.ingress.fqdn" -o tsv
Write-Host "Backend FQDN: $backendFqdn" -ForegroundColor Green

# Step 6: Deploy Proxy Container App (Frontend + API Proxy)
Write-Host "`n[6/7] Deploying Proxy Container App..." -ForegroundColor Yellow
az containerapp create `
    --name navy-proxy `
    --resource-group $ResourceGroup `
    --environment $Environment `
    --image "${acrLoginServer}/navy-proxy:latest" `
    --target-port 3001 `
    --ingress external `
    --min-replicas 1 `
    --max-replicas 5 `
    --cpu 0.5 `
    --memory 1.0Gi `
    --registry-server $acrLoginServer `
    --registry-username $acrUsername `
    --registry-password $acrPassword `
    --env-vars "BACKEND_URL=https://${backendFqdn}" "NODE_ENV=production"

# Step 7: Get application URL
Write-Host "`n[7/7] Deployment Complete!" -ForegroundColor Green
$appUrl = az containerapp show --name navy-proxy --resource-group $ResourceGroup --query "properties.configuration.ingress.fqdn" -o tsv

Write-Host "`n=== Deployment Summary ===" -ForegroundColor Cyan
Write-Host "Resource Group: $ResourceGroup" -ForegroundColor White
Write-Host "Container Registry: $acrLoginServer" -ForegroundColor White
Write-Host "Backend (Internal): https://$backendFqdn" -ForegroundColor White
Write-Host "Application URL: https://$appUrl" -ForegroundColor Green
Write-Host "`nYour Navy Asset Manager is now live!" -ForegroundColor Green
