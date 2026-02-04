#!/bin/bash
# Azure Container Apps Deployment Script for Navy Asset Manager
# Prerequisites: Azure CLI installed and logged in (az login)

set -e

# Configuration
RESOURCE_GROUP="${RESOURCE_GROUP:-navy-asset-manager-rg}"
LOCATION="${LOCATION:-eastus}"
ENVIRONMENT="${ENVIRONMENT:-navy-asset-env}"
ACR_NAME="${ACR_NAME:-navyassetacr}"

echo "=== Navy Asset Manager Azure Deployment ==="

# Step 1: Create Resource Group
echo -e "\n[1/7] Creating Resource Group..."
az group create --name $RESOURCE_GROUP --location $LOCATION

# Step 2: Create Azure Container Registry
echo -e "\n[2/7] Creating Azure Container Registry..."
az acr create --resource-group $RESOURCE_GROUP --name $ACR_NAME --sku Basic --admin-enabled true 2>/dev/null || echo "ACR already exists"

# Get ACR credentials
ACR_LOGIN_SERVER=$(az acr show --name $ACR_NAME --resource-group $RESOURCE_GROUP --query loginServer -o tsv)
ACR_USERNAME=$(az acr credential show --name $ACR_NAME --resource-group $RESOURCE_GROUP --query username -o tsv)
ACR_PASSWORD=$(az acr credential show --name $ACR_NAME --resource-group $RESOURCE_GROUP --query "passwords[0].value" -o tsv)

echo "ACR Login Server: $ACR_LOGIN_SERVER"

# Step 3: Build and push Docker images to ACR
echo -e "\n[3/7] Building and pushing Docker images to ACR..."

# Login to ACR
az acr login --name $ACR_NAME

# Build and push backend image
echo "Building backend image..."
docker build -t "${ACR_LOGIN_SERVER}/navy-backend:latest" -f backend/Dockerfile .
docker push "${ACR_LOGIN_SERVER}/navy-backend:latest"

# Build and push proxy image
echo "Building proxy image..."
docker build -t "${ACR_LOGIN_SERVER}/navy-proxy:latest" -f proxy/Dockerfile .
docker push "${ACR_LOGIN_SERVER}/navy-proxy:latest"

# Step 4: Create Container Apps Environment
echo -e "\n[4/7] Creating Container Apps Environment..."
az containerapp env create \
    --name $ENVIRONMENT \
    --resource-group $RESOURCE_GROUP \
    --location $LOCATION 2>/dev/null || echo "Environment already exists"

# Step 5: Deploy Backend Container App
echo -e "\n[5/7] Deploying Backend Container App..."
az containerapp create \
    --name navy-backend \
    --resource-group $RESOURCE_GROUP \
    --environment $ENVIRONMENT \
    --image "${ACR_LOGIN_SERVER}/navy-backend:latest" \
    --target-port 5000 \
    --ingress internal \
    --min-replicas 1 \
    --max-replicas 3 \
    --cpu 0.5 \
    --memory 1.0Gi \
    --registry-server $ACR_LOGIN_SERVER \
    --registry-username $ACR_USERNAME \
    --registry-password $ACR_PASSWORD \
    --env-vars "ASPNETCORE_ENVIRONMENT=Production"

# Get backend FQDN for internal communication
BACKEND_FQDN=$(az containerapp show --name navy-backend --resource-group $RESOURCE_GROUP --query "properties.configuration.ingress.fqdn" -o tsv)
echo "Backend FQDN: $BACKEND_FQDN"

# Step 6: Deploy Proxy Container App (Frontend + API Proxy)
echo -e "\n[6/7] Deploying Proxy Container App..."
az containerapp create \
    --name navy-proxy \
    --resource-group $RESOURCE_GROUP \
    --environment $ENVIRONMENT \
    --image "${ACR_LOGIN_SERVER}/navy-proxy:latest" \
    --target-port 3001 \
    --ingress external \
    --min-replicas 1 \
    --max-replicas 5 \
    --cpu 0.5 \
    --memory 1.0Gi \
    --registry-server $ACR_LOGIN_SERVER \
    --registry-username $ACR_USERNAME \
    --registry-password $ACR_PASSWORD \
    --env-vars "BACKEND_URL=https://${BACKEND_FQDN}" "NODE_ENV=production"

# Step 7: Get application URL
echo -e "\n[7/7] Deployment Complete!"
APP_URL=$(az containerapp show --name navy-proxy --resource-group $RESOURCE_GROUP --query "properties.configuration.ingress.fqdn" -o tsv)

echo ""
echo "=== Deployment Summary ==="
echo "Resource Group: $RESOURCE_GROUP"
echo "Container Registry: $ACR_LOGIN_SERVER"
echo "Backend (Internal): https://$BACKEND_FQDN"
echo "Application URL: https://$APP_URL"
echo ""
echo "Your Navy Asset Manager is now live!"
