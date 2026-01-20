#!/bin/bash
# Database migration script
# Safely executes EF Core migrations with rollback capability

set -e

CONNECTION_STRING="${ConnectionStrings__DefaultConnection}"
MIGRATION_PROJECT="${1:-src/Modules/Auth/Auth.Infrastructure}"

echo "Starting database migration..."
echo "Migration project: $MIGRATION_PROJECT"
echo "Connection string: ${CONNECTION_STRING:0:20}..."

# Create backup before migration
echo "Creating database backup..."
BACKUP_FILE="backup_$(date +%Y%m%d_%H%M%S).sql"
pg_dump "$CONNECTION_STRING" > "/backups/$BACKUP_FILE"
echo "Backup created: $BACKUP_FILE"

# Run migrations
echo "Running migrations..."
dotnet ef database update --project "$MIGRATION_PROJECT" --connection "$CONNECTION_STRING"

# Verify migration
echo "Verifying migration..."
dotnet ef migrations list --project "$MIGRATION_PROJECT" --connection "$CONNECTION_STRING"

echo "Migration completed successfully!"


