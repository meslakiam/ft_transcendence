all: up

HTTPS_PORT ?= 8443
SECRETS_GID ?= $(shell id -g)
export SECRETS_GID

up: env secrets
	docker compose up -d

up-build: env secrets
	docker compose up -d --build

build: env secrets
	docker compose build

test: up-build
	@echo "Waiting for the API through nginx on https://localhost:$(HTTPS_PORT)..."
	@for i in $$(seq 1 30); do \
		if curl -kfsS "https://localhost:$(HTTPS_PORT)/health" > /dev/null; then \
			echo "API is ready"; \
			break; \
		fi; \
		if [ $$i -eq 30 ]; then \
			echo "API did not become ready in time"; \
			exit 1; \
		fi; \
		sleep 1; \
	done
	docker run --rm \
		--add-host=host.docker.internal:host-gateway \
		-v "$(PWD)/test/postman:/etc/newman" \
		postman/newman:alpine \
		run /etc/newman/transcendence.postman_collection.json \
		--insecure \
		--env-var baseUrl=https://host.docker.internal:$(HTTPS_PORT)

env:
	@test -f .env || cp .env.example .env

down:
	docker compose down --remove-orphans

clean:
	docker compose down

fclean:
	docker compose down -v --rmi local --remove-orphans
	rm -rf secrets

re: fclean all

secrets: env
	./gen-secrets.sh

.PHONY: all up up-build build test down clean fclean re env secrets
