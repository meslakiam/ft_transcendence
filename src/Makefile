watch:
	DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet watch --project API/API.csproj

run: 
	dotnet run --project API/API.csproj

setup: up ef_update

ef_migration:
	dotnet ef migrations add InitialCreate -s API -p Infrastructure
	
ef_update:
	dotnet ef database update -s API -p Infrastructure

ef_install:
	dotnet tool install --global dotnet-ef

up: secrets 
	@echo "Starting containers, waiting for the database to become healthy ..."
	docker compose up -d --wait
	@echo "Database is ready."

up-sql: secrets 
	docker compose up -d --wait mssql

down:
	docker compose down

secrets: env
	./gen-secrete.sh

env:
	cp .env.example .env

.PHONY: watch run setup ef_migration ef_update ef_install up up-sql down secrets env 