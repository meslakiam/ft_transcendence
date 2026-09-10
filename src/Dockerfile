# ---------- build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the project files first so `restore` is cached
# as long as the dependencies do not change.
COPY MySkinet.slnx ./
COPY API/API.csproj API/
COPY Core/Core.csproj Core/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
RUN dotnet restore API/API.csproj

# Copy the rest of the sources and publish
COPY API/ API/
COPY Core/ Core/
COPY Infrastructure/ Infrastructure/
RUN dotnet publish API/API.csproj -c Release -o /app/publish --no-restore

# ---------- database update stage ----------
# One-shot image: applies the migrations to the database, then exits.
# Needs the SDK, so it reuses the build stage instead of the runtime one.
FROM build AS dbupdate
RUN dotnet tool install --global dotnet-ef --version 10.0.11
ENV PATH="${PATH}:/root/.dotnet/tools"
WORKDIR /src
ENTRYPOINT ["dotnet", "ef", "database", "update", "-s", "API", "-p", "Infrastructure"]

# ---------- runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080

COPY --from=build /app/publish ./

EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["dotnet", "API.dll"]
