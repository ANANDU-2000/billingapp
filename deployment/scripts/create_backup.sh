#!/bin/bash
# ==============================================================================
# StarPlus POS - Database Backup Script
# ==============================================================================
# Purpose: Create SQLite backup with automatic rotation
# Usage: ./create_backup.sh [path_to_sqlite_db]
# ==============================================================================

set -e  # Exit on error

# Configuration
BACKUP_DIR="./backups"
DB_FILE="${1:-backend/FrozenApi/frozen_billing.db}"
TIMESTAMP=$(date +"%Y%m%d_%H%M%S")
BACKUP_FILE="${BACKUP_DIR}/starplus-db-${TIMESTAMP}.db"
LOG_FILE="${BACKUP_DIR}/backup.log"
RETENTION_DAYS=30

# Colors for output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

# Create backup directory if not exists
mkdir -p "$BACKUP_DIR"

# Log function
log() {
    echo "[$(date +'%Y-%m-%d %H:%M:%S')] $1" | tee -a "$LOG_FILE"
}

log "========================================"
log "Starting database backup"
log "Database file: $DB_FILE"
log "========================================"

# Verify database file exists
if [ ! -f "$DB_FILE" ]; then
    echo -e "${RED}❌ ERROR: SQLite database not found at $DB_FILE${NC}"
    echo "Pass the correct path as an argument if the database is elsewhere."
    exit 1
fi
# Create backup by copying database file
echo -e "${GREEN}📦 Creating backup...${NC}"
if cp "$DB_FILE" "$BACKUP_FILE"; then
    BACKUP_SIZE=$(du -h "$BACKUP_FILE" | cut -f1)
    log "✅ Backup created successfully: $BACKUP_FILE ($BACKUP_SIZE)"
    echo -e "${GREEN}✅ Backup created: $BACKUP_FILE ($BACKUP_SIZE)${NC}"
else
    log "❌ Backup FAILED"
    echo -e "${RED}❌ Backup FAILED${NC}"
    exit 1
fi

# Compress backup
echo -e "${GREEN}🗜️  Compressing backup...${NC}"
if gzip -f "$BACKUP_FILE"; then
    COMPRESSED_FILE="${BACKUP_FILE}.gz"
    COMPRESSED_SIZE=$(du -h "$COMPRESSED_FILE" | cut -f1)
    log "✅ Backup compressed: ${COMPRESSED_FILE} ($COMPRESSED_SIZE)"
    echo -e "${GREEN}✅ Compressed: ${COMPRESSED_FILE} ($COMPRESSED_SIZE)${NC}"
else
    log "⚠️  Compression failed, keeping uncompressed backup"
    echo -e "${YELLOW}⚠️  Compression failed, keeping uncompressed backup${NC}"
fi

# Delete old backups (older than RETENTION_DAYS)
echo -e "${GREEN}🗑️  Cleaning old backups (retention: $RETENTION_DAYS days)...${NC}"
OLD_BACKUPS=$(find "$BACKUP_DIR" -name "starplus-db-*.db*" -type f -mtime +$RETENTION_DAYS)

if [ -n "$OLD_BACKUPS" ]; then
    echo "$OLD_BACKUPS" | while read -r OLD_FILE; do
        rm -f "$OLD_FILE"
        log "🗑️  Deleted old backup: $OLD_FILE"
        echo -e "${YELLOW}🗑️  Deleted: $(basename "$OLD_FILE")${NC}"
    done
else
    log "ℹ️  No old backups to delete"
    echo -e "${GREEN}ℹ️  No old backups to delete${NC}"
fi

# Count remaining backups
BACKUP_COUNT=$(find "$BACKUP_DIR" -name "starplus-db-*.db*" -type f | wc -l)
log "📊 Total backups: $BACKUP_COUNT"
echo -e "${GREEN}📊 Total backups: $BACKUP_COUNT${NC}"

# Optional: Upload to S3 (uncomment if using AWS S3)
# if command -v aws &> /dev/null; then
#     S3_BUCKET="starplus-backups"
#     echo -e "${GREEN}☁️  Uploading to S3...${NC}"
#     if aws s3 cp "${COMPRESSED_FILE:-$BACKUP_FILE}" "s3://$S3_BUCKET/"; then
#         log "✅ Uploaded to S3: s3://$S3_BUCKET/$(basename "${COMPRESSED_FILE:-$BACKUP_FILE}")"
#         echo -e "${GREEN}✅ Uploaded to S3${NC}"
#     else
#         log "⚠️  S3 upload failed"
#         echo -e "${YELLOW}⚠️  S3 upload failed${NC}"
#     fi
# fi

log "========================================"
log "Backup completed successfully"
log "========================================"
echo -e "${GREEN}✅ Backup process complete!${NC}"

exit 0

