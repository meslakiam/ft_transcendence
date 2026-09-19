# Transendence

## Local development bootstrap

Run the setup script once on a new machine:

```bash
chmod +x scripts/setup-vscode.sh scripts/start-dev.sh
./scripts/setup-vscode.sh
```

Then start the development stack:

```bash
./scripts/start-dev.sh
```

This creates a reusable VS Code config in `.vscode/` and starts the SQL container.

## Run the API

```bash
dotnet watch --project API/API.csproj
```
