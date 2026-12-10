DOTNET ?= dotnet
CONFIG ?= Debug

ENGINE_DIR := engine
SLN        := $(ENGINE_DIR)/GeminiMoons.slnx
HOST_PROJ  := $(ENGINE_DIR)/src/GeminiMoons.Host/GeminiMoons.Host.csproj


.DEFAULT_GOAL := help
.PHONY: help restore build rebuild test test-verbose test-filter run clean

help: ## Muestra los objetivos disponibles
	@awk 'BEGIN {FS = ":.*## "} /^[a-zA-Z_-]+:.*## / {printf "  %-14s %s\n", $$1, $$2}' $(MAKEFILE_LIST)

restore: ## Restaura dependencias NuGet de la solución
	$(DOTNET) restore $(SLN)

build: restore ## Compila la solución completa
	$(DOTNET) build $(SLN) -c $(CONFIG) --no-restore

rebuild: clean build ## Limpia y vuelve a compilar

test: build ## Ejecuta todos los tests (xUnit)
	$(DOTNET) test $(SLN) -c $(CONFIG) --no-build

test-verbose: build ## Ejecuta todos los tests con salida detallada
	$(DOTNET) test $(SLN) -c $(CONFIG) --no-build --logger "console;verbosity=detailed"

test-filter: build ## Ejecuta tests filtrados: make test-filter FILTER=ConfigLoader
	@test -n "$(FILTER)" || (echo "Falta FILTER. Ej: make test-filter FILTER=Load_SimulationJson_ReadValues" && exit 1)
	$(DOTNET) test $(SLN) -c $(CONFIG) --no-build --filter "FullyQualifiedName~$(FILTER)"

run: build ## Ejecuta el host de C#
	$(DOTNET) run --project $(HOST_PROJ) -c $(CONFIG) --no-build

clean: ## Limpia los artefactos de compilación (bin/ y obj/)
	$(DOTNET) clean $(SLN) -c $(CONFIG)
	find $(ENGINE_DIR) -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +