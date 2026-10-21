all: up

up: env secrets
	docker compose up -d

up-build: env secrets
	docker compose up -d --build

build: env secrets
	docker compose build

test: up
	@echo "Waiting for API on http://localhost:8080..."
	@for i in $$(seq 1 30); do \
		if curl -fsS http://localhost:8080/api/Products > /dev/null; then \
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
		--network host \
		-v $(PWD)/test/postman:/etc/newman \
		postman/newman:alpine \
		run /etc/newman/transcendence.postman_collection.json \
		--env-var baseUrl=http://localhost:8080

env:
	@if [ ! -f .env ]; then cp .env.example .env; fi

down:
	docker compose down --remove-orphans

clean:
	docker compose down

fclean:
	docker compose down -v --rmi local --remove-orphans
	rm -rf secrets

re: fclean all

env:
	@test -f .env || cp .env.example .env

secrets: env
	./gen-secrets.sh

<<<<<<< HEAD
.PHONY: all up up-build build test down clean fclean re secrets
=======
.PHONY: all up down clean fclean re env secrets
>>>>>>> origin/main
