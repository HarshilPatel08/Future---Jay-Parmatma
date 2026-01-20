#!/bin/bash
# Redis backup script
# Creates RDB snapshots with retention policy

set -e

BACKUP_DIR="/backups/redis"
RETENTION_DAYS=7
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
REDIS_HOST="${REDIS_HOST:-localhost}"
REDIS_PORT="${REDIS_PORT:-6379}"
REDIS_PASSWORD="${REDIS_PASSWORD:-}"

echo "Starting Redis backup..."
echo "Backup directory: $BACKUP_DIR"
echo "Retention: $RETENTION_DAYS days"

# Create backup directory if it doesn't exist
mkdir -p "$BACKUP_DIR"

# Trigger Redis BGSAVE
if [ -n "$REDIS_PASSWORD" ]; then
    redis-cli -h "$REDIS_HOST" -p "$REDIS_PORT" -a "$REDIS_PASSWORD" BGSAVE
else
    redis-cli -h "$REDIS_HOST" -p "$REDIS_PORT" BGSAVE
fi

# Wait for BGSAVE to complete
echo "Waiting for BGSAVE to complete..."
while true; do
    if [ -n "$REDIS_PASSWORD" ]; then
        STATUS=$(redis-cli -h "$REDIS_HOST" -p "$REDIS_PORT" -a "$REDIS_PASSWORD" LASTSAVE)
    else
        STATUS=$(redis-cli -h "$REDIS_HOST" -p "$REDIS_PORT" LASTSAVE)
    fi
    
    if [ "$STATUS" != "0" ]; then
        break
    fi
    sleep 1
done

# Copy RDB file
RDB_FILE="/data/dump.rdb"
BACKUP_FILE="$BACKUP_DIR/redis_backup_$TIMESTAMP.rdb"

if [ -f "$RDB_FILE" ]; then
    cp "$RDB_FILE" "$BACKUP_FILE"
    echo "Backup created successfully: $BACKUP_FILE"
    echo "Backup size: $(du -h "$BACKUP_FILE" | cut -f1)"
else
    echo "ERROR: RDB file not found!"
    exit 1
fi

# Cleanup old backups
echo "Cleaning up backups older than $RETENTION_DAYS days..."
find "$BACKUP_DIR" -name "redis_backup_*.rdb" -type f -mtime +$RETENTION_DAYS -delete
echo "Cleanup completed"

echo "Redis backup process completed successfully!"


