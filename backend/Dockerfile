FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/NavyAssetManager.Api/NavyAssetManager.Api.csproj backend/NavyAssetManager.Api/
RUN dotnet restore backend/NavyAssetManager.Api/NavyAssetManager.Api.csproj

COPY backend/ backend/
RUN dotnet publish backend/NavyAssetManager.Api/NavyAssetManager.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "NavyAssetManager.Api.dll"]
