# syntax=docker/dockerfile:1

ARG DOTNET_VERSION=10.0

# =========================
# Build stage
# =========================
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build

WORKDIR /src

# Copy project files first to maximize restore cache reuse
COPY API/API.csproj API/
COPY Core/Core.csproj Core/
COPY Infrastructure/Infrastructure.csproj Infrastructure/

# Restore dependencies
RUN dotnet restore API/API.csproj

# Copy the rest of the backend source
COPY . .

# Publish the API
RUN dotnet publish API/API.csproj \
    --configuration Release \
    --output /app/publish


# =========================
# Runtime stage
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime

WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080

# Copy only the published application
COPY --from=build /app/publish ./

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "API.dll"]