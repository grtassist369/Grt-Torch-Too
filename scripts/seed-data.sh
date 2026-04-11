#!/bin/bash

# seed-data.sh
# Purpose: Seed database with initial test data
# Usage: ./seed-data.sh
# Date: April 4, 2026

set -e

echo "=========================================="
echo "Seeding Database"
echo "=========================================="

# Configuration
SERVER=${DB_SERVER:-"localhost"}
DATABASE=${DB_NAME:-"GrtTorchBearer"}
USER=${DB_USER:-"sa"}
PASSWORD=${DB_PASSWORD:-"YourPassword123!"}

echo "Seeding test data..."

# Run seed script
sqlcmd -S "$SERVER" -d "$DATABASE" -U "$USER" -P "$PASSWORD" -i "database/seeds/sample_data.sql"

echo ""
echo "=========================================="
echo "Database Seeding Complete!"
echo "=========================================="
echo "You can now start the application."
