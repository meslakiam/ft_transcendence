#!/bin/sh

set -e

gen_secret() {
    file="$1"
    size="$2"

    if [ -s "$file" ]; then
        return
    fi

    mkdir -p "$(dirname "$file")"

    head -c "$size" /dev/urandom \
        | base64 \
        | cut -c "1-$size" \
        | tr -d '\n' > "$file"

    chmod 644 "$file"

    echo "Generated secret $file"
}

load_env_file() {
    if [ -f .env ]; then
        set -a
        . ./.env
        set +a
    fi
}

mkdir -p secrets

gen_secret secrets/db_sa_password 32

load_env_file

db_server="${DB_SERVER:-mssql,1433}"
db_name="${DB_NAME:-Ecommerce}"
db_user="${DB_USER:-sa}"
db_password="$(cat secrets/db_sa_password)"

desired_connection_string="Server=${db_server};Database=${db_name};User Id=${db_user};Password=${db_password};TrustServerCertificate=True;Encrypt=False;"

current_connection_string=""
if [ -f secrets/connection_string ]; then
    current_connection_string="$(cat secrets/connection_string)"
fi

if [ "$current_connection_string" != "$desired_connection_string" ]; then
    printf '%s\n' "$desired_connection_string" > secrets/connection_string
    chmod 644 secrets/connection_string
    echo "Updated secret secrets/connection_string"
fi
