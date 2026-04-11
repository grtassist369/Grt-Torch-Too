#!/bin/bash

# migrate-database.sh
# Purpose: Run Entity Framework Core migrations
# Usage: ./migrate-database.sh
# Date: April 4, 2026

set -e

echo "=========================================="
echo "Running Database Migrations"
echo "=========================================="

cd "$(dirname "$0")/.."

# Build the project
echo "Building project..."
dotnet build

# Remove old migrations if any
echo "Cleaning previous migrations..."
dotnet ef migrations remove -f || true

# Add new migrations
echo "Adding migrations..."
dotnet ef migrations add InitialCreate

# Update database
echo "Applying migrations to database..."
dotnet ef database update

echo ""
echo "=========================================="
echo "Migrations Complete!"
echo "=========================================="
