all: up

HTTPS_PORT ?= 8443
SECRETS_GID ?= $(shell id -g)
export SECRETS_GID

TEST_BASE_URL ?= https://localhost:$(HTTPS_PORT)
TEST_COLLECTION ?= postman/collections/Marketplace
TEST_REPORTS ?= postman/reports
TEST_SECTION ?=
SECTION ?=
# Also support `make test section 1` (space-separated Make goals).
GOAL_SECTION := $(if $(filter section,$(MAKECMDGOALS)),$(word 3,$(MAKECMDGOALS)),)
section ?= $(if $(strip $(TEST_SECTION)),$(TEST_SECTION),$(if $(strip $(SECTION)),$(SECTION),$(GOAL_SECTION)))
OPEN ?= $(if $(CI),0,1)
POSTMAN_CLI ?= postman
export POSTMAN_CLI

TEST_SECTION_GOALS := 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22

TEST_ARGS = --base-url "$(TEST_BASE_URL)" --collection "$(TEST_COLLECTION)" --reports-dir "$(TEST_REPORTS)" $(if $(strip $(section)),--section "$(section)",) $(if $(filter 1,$(OPEN)),--open,)

up: env secrets
	docker compose up -d

up-build: env secrets
	docker compose up -d --build

build: env secrets
	docker compose build

test: up
	@echo "Waiting for the API through nginx on $(TEST_BASE_URL)..."
	@for i in $$(seq 1 30); do \
		if curl -kfsS "$(TEST_BASE_URL)/health" > /dev/null; then \
			echo "API is ready"; \
			break; \
		fi; \
		if [ $$i -eq 30 ]; then \
			echo "API did not become ready in time"; \
			exit 1; \
		fi; \
		sleep 1; \
	done
	@node postman/tools/run-api-tests.mjs $(TEST_ARGS)

test-only:
	@node postman/tools/run-api-tests.mjs $(TEST_ARGS)

test-sections:
	@node postman/tools/run-api-tests.mjs --list --collection "$(TEST_COLLECTION)"

test-report:
	@test -f "$(TEST_REPORTS)/latest.html" || { echo "No report yet. Run 'make test' first."; exit 1; }
	@if command -v xdg-open >/dev/null 2>&1; then xdg-open "$(TEST_REPORTS)/latest.html"; else echo "Open $(TEST_REPORTS)/latest.html"; fi

test-clean:
	rm -rf "$(TEST_REPORTS)" postman/.tmp

# No-op goals so `make test section 1` works as well as `make test section=1`.
section:
	@:

$(TEST_SECTION_GOALS):
	@:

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

.PHONY: all up up-build build test test-only test-sections test-report test-clean down clean fclean re env secrets section $(TEST_SECTION_GOALS)
