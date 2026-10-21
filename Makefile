up: secrets
	docker compose up -d

up-sql: secrets
	docker compose up -d mssql

down:
	docker compose down --remove-orphans

secrets: env
	./gen-secrete.sh

env:
	cp .env.example API/.env