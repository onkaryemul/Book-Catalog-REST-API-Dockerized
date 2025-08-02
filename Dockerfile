# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy csproj and restore as distinct layers
COPY BookCatalogRestAPI/BookCatalogRestAPI.csproj ./BookCatalogRestAPI/
RUN dotnet restore ./BookCatalogRestAPI/BookCatalogRestAPI.csproj

# Copy everything else and publish (optimized for runtime)
COPY BookCatalogRestAPI/ ./BookCatalogRestAPI/
RUN dotnet publish ./BookCatalogRestAPI/BookCatalogRestAPI.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

ENTRYPOINT ["dotnet", "BookCatalogRestAPI.dll"]