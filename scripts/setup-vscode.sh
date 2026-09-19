#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SETTINGS_DIR="$ROOT_DIR/.vscode"
SETTINGS_FILE="$SETTINGS_DIR/settings.json"
EXTENSIONS_FILE="$SETTINGS_DIR/extensions.json"

mkdir -p "$SETTINGS_DIR"

cat > "$SETTINGS_FILE" <<'EOF'
{
  "workbench.colorTheme": "Default Dark+",
  "editor.fontFamily": "Cascadia Code, Consolas, 'Courier New', monospace",
  "editor.fontLigatures": true,
  "editor.fontSize": 14,
  "editor.lineHeight": 1.6,
  "editor.semanticTokenColorCustomizations": {
    "enabled": true
  },
  "files.trimTrailingWhitespace": true,
  "editor.formatOnSave": true,
  "dotnet.defaultSolution": "transendence.slnx"
}
EOF

cat > "$EXTENSIONS_FILE" <<'EOF'
{
  "recommendations": [
    "ms-dotnettools.csdevkit",
    "ms-dotnettools.csharp",
    "ms-azuretools.vscode-docker",
    "ms-mssql.mssql",
    "ms-vscode.vscode-json",
    "editorconfig.editorconfig"
  ]
}
EOF

echo "VS Code workspace settings created at $SETTINGS_DIR"
echo "Open this folder in VS Code and install the recommended extensions."
