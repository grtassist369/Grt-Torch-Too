#!/bin/bash

# setup-database.sh
# Purpose: Initialize GRT Torch Bearer database with all required tables and indexes
# Usage: ./setup-database.sh
# Date: April 4, 2026

set -e

echo "=========================================="
echo "GRT Torch Bearer Database Setup"
echo "=========================================="

# Configuration
SERVER=${DB_SERVER:-"localhost"}
DATABASE=${DB_NAME:-"GrtTorchBearer"}
USER=${DB_USER:-"sa"}
PASSWORD=${DB_PASSWORD:-"YourPassword123!"}

echo "Database Server: $SERVER"
echo "Database Name: $DATABASE"
echo "Starting setup..."

# Create database
echo "Creating database..."
sqlcmd -S "$SERVER" -U "$USER" -P "$PASSWORD" -Q "
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '$DATABASE')
BEGIN
    CREATE DATABASE [$DATABASE]
END
"

echo "Database created/verified."

# Execute schema scripts in order
echo "Creating tables..."
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/schemas/mssql/001_users.sql"
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/schemas/mssql/002_registration.sql"
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/schemas/mssql/003_identity.sql"
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/schemas/mssql/004_profiles.sql"
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/schemas/mssql/005_market_activation.sql"
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/schemas/mssql/006_business_accounts.sql"
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/schemas/mssql/007_advanced_features.sql"
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/schemas/mssql/008_analytics_audit.sql"

echo "Tables created successfully."

# Verify
echo "Verifying database structure..."
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -Q "
SELECT COUNT(*) AS TABLE_COUNT FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo'
"

echo ""
echo "=========================================="
echo "Database Setup Complete!"
echo "=========================================="
echo "Next steps:"
echo "1. Run seed data: ./seed-data.sh"
echo "2. Configure appsettings.json"
echo "3. Start the application"
