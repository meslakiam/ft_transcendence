watch: up
	dotnet watch --project API/API.csproj

run: up
	dotnet run --project API/API.csproj

ef_migration:
	dotnet ef migrations add InitialCreate -s API -p Infrastructure
	
ef_update:
	dotnet ef database update -s API -p Infrastructure

up: secrets 
	docker compose up -d

up-sql: secrets 
	docker compose up -d sqlServer

down:
	docker compose down

secrets: env
	./gen-secrete.sh

env:
	cp .env.example .env