# Notifications Module - Database Migration Guide

## Overview

This guide explains how to create and apply database migrations for the Notifications module.

---

## Prerequisites

1. **EF Core Tools**: Install if not already installed
   ```bash
   dotnet tool install --global dotnet-ef
   ```

2. **Database**: PostgreSQL database must be running and accessible

3. **Connection String**: Update `appsettings.json` with correct connection string

---

## Create Initial Migration

Navigate to the Notifications.Infrastructure project directory:

```bash
cd src/Modules/Notifications/Notifications.Infrastructure
```

Create the initial migration:

```bash
dotnet ef migrations add InitialNotificationsSchema --context NotificationsDbContext --startup-project ../Notifications.API
```

This will create a migration file in `Migrations/` folder.

---

## Review Migration

Review the generated migration file to ensure it's correct:

- Schema: `notifications`
- Table: `Notifications`
- Indexes: All required indexes are created
- Enums: Stored as strings
- Default values: `RetryCount` = 0, `IsRead` = false

---

## Apply Migration

Apply the migration to the database:

```bash
dotnet ef database update --context NotificationsDbContext --startup-project ../Notifications.API
```

This will:
1. Create the `notifications` schema if it doesn't exist
2. Create the `Notifications` table
3. Create all indexes
4. Set up the migrations history table

---

## Verify Migration

Connect to PostgreSQL and verify:

```sql
-- Check schema exists
SELECT schema_name FROM information_schema.schemata WHERE schema_name = 'notifications';

-- Check table exists
SELECT table_name FROM information_schema.tables 
WHERE table_schema = 'notifications' AND table_name = 'Notifications';

-- Check indexes
SELECT indexname FROM pg_indexes 
WHERE schemaname = 'notifications' AND tablename = 'Notifications';
```

---

## Rollback Migration (if needed)

To rollback the last migration:

```bash
dotnet ef database update <PreviousMigrationName> --context NotificationsDbContext --startup-project ../Notifications.API
```

To remove the last migration (before applying):

```bash
dotnet ef migrations remove --context NotificationsDbContext --startup-project ../Notifications.API
```

---

## Troubleshooting

### Error: "No DbContext was found"

**Solution**: Ensure you're running the command from the correct directory and specify the startup project.

### Error: "Connection string not found"

**Solution**: Check `appsettings.json` in the API project has the correct connection string.

### Error: "Schema already exists"

**Solution**: The schema may have been created manually. This is fine, the migration will still work.

---

## Next Steps

After applying the migration:

1. **Configure Email Settings**: Update `appsettings.json` with SMTP settings
2. **Test Notifications**: Trigger domain events and verify notifications are created
3. **Monitor Background Service**: Check logs to ensure notifications are being processed

---

## Migration Files Location

Migrations are stored in:
```
src/Modules/Notifications/Notifications.Infrastructure/Migrations/
```

---

**Note**: Always backup your database before applying migrations in production.


