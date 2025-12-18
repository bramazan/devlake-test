#!/bin/bash
set -e

# Create additional databases
psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<-EOSQL
    CREATE DATABASE ledgerdb;
    GRANT ALL PRIVILEGES ON DATABASE ledgerdb TO $POSTGRES_USER;
EOSQL

echo "Additional database 'ledgerdb' created successfully!"
