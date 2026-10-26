#!/bin/sh

set -eu
umask 077

SECRETS_DIR="secrets"
CERT_DIR="$SECRETS_DIR/certs"
PASSWORD_FILE="$SECRETS_DIR/db_sa_password"
CERT_FILE="$CERT_DIR/dev.crt"
KEY_FILE="$CERT_DIR/dev.key"

mkdir -p "$CERT_DIR"

# Generate the SQL Server password if missing.
if [ ! -s "$PASSWORD_FILE" ]; then
    RANDOM_PASSWORD="$(
        printf '%s%s%s%s%s' \
            "$(LC_ALL=C tr -dc 'A-Z' < /dev/urandom | head -c 1)" \
            "$(LC_ALL=C tr -dc 'a-z' < /dev/urandom | head -c 1)" \
            "$(LC_ALL=C tr -dc '0-9' < /dev/urandom | head -c 1)" \
            "$(LC_ALL=C tr -dc '!@#$%^&*' < /dev/urandom | head -c 1)" \
            "$(LC_ALL=C tr -dc 'A-Za-z0-9!@#$%^&*' < /dev/urandom | head -c 28)"
    )"

    printf '%s' "$RANDOM_PASSWORD" > "$PASSWORD_FILE"
    echo "Generated SQL Server password"
else
    echo "SQL Server password already exists"
fi

chmod 600 "$PASSWORD_FILE"

# Regenerate the certificate if requested.
if [ "${1:-}" = "--regenerate-certs" ]; then
    rm -f "$CERT_FILE" "$KEY_FILE"
    echo "Old certificate removed"
fi

# Generate the HTTPS certificate if missing.
if [ ! -s "$CERT_FILE" ] || [ ! -s "$KEY_FILE" ]; then
    command -v openssl >/dev/null 2>&1 || {
        echo "Error: openssl is not installed" >&2
        exit 1
    }

    openssl req \
        -x509 \
        -newkey rsa:2048 \
        -sha256 \
        -nodes \
        -days 365 \
        -subj "/CN=localhost" \
        -addext "subjectAltName=DNS:localhost,IP:127.0.0.1" \
        -out "$CERT_FILE" \
        -keyout "$KEY_FILE"

    echo "Generated HTTPS certificate"
fi

chmod 644 "$CERT_FILE"
chmod 600 "$KEY_FILE"

# Docker file-backed secrets preserve the host file's owner, group, and mode.
# The Compose services receive SECRETS_GID as a supplementary group, so a 640
# file owned by the invoking user is readable by SQL Server and the API without
# being world-readable. `make` exports SECRETS_GID from `id -g`.
SECRETS_GID="${SECRETS_GID:-$(id -g)}"
chgrp "$SECRETS_GID" "$PASSWORD_FILE" "$KEY_FILE"
chmod 640 "$PASSWORD_FILE" "$KEY_FILE"
chmod 644 "$CERT_FILE"

# Keep the secret directories private even if a file is accidentally created
# with looser permissions. Container file mounts do not need directory access;
# the nginx certificate directory is read by the container's root master.
chmod 700 "$SECRETS_DIR" "$CERT_DIR"

echo "Secrets are group-readable by GID $SECRETS_GID"
