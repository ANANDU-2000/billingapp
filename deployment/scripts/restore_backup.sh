#!/bin/bash
# ==============================================================================
# StarPlus POS - Database Restore Script
# ==============================================================================
# Purpose: Safely restore SQLite backup with validation
# Usage: ./restore_backup.sh <backup_file.db.gz> [target_db_path]
# ==============================================================================

set -e  # Exit on error

# Colors
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m'

# Check arguments
if [ $# -eq 0 ]; then
    echo -e "${RED}❌ ERROR: No backup file specified${NC}"
    echo "Usage: ./restore_backup.sh <backup_file.db.gz> [target_db_path]"
    echo "Example: ./restore_backup.sh backups/starplus-db-20251111_120000.db.gz backend/FrozenApi/frozen_billing.db"
    exit 1
fi

BACKUP_FILE="$1"
TARGET_DB="${2:-backend/FrozenApi/frozen_billing.db}"

# Verify backup file exists
if [ ! -f "$BACKUP_FILE" ]; then
    echo -e "${RED}❌ ERROR: Backup file not found: $BACKUP_FILE${NC}"
    exit 1
fi

echo -e "${GREEN}========================================${NC}"
echo -e "${GREEN}StarPlus POS - SQLite Restore${NC}"
echo -e "${GREEN}========================================${NC}"
echo ""
echo -e "${YELLOW}Backup file: $BACKUP_FILE${NC}"
echo -e "${YELLOW}File size: $(du -h "$BACKUP_FILE" | cut -f1)${NC}"
echo -e "${YELLOW}Target DB: $TARGET_DB${NC}"
echo ""

# Ensure backup directory exists for safety copy
mkdir -p ./backups

# Safety confirmation
echo -e "${RED}⚠️  WARNING: This will OVERWRITE ${TARGET_DB}!${NC}"
echo -e "${YELLOW}Are you sure you want to continue? (yes/no)${NC}"
read -r CONFIRM

if [ "$CONFIRM" != "yes" ]; then
    echo -e "${YELLOW}Restore cancelled${NC}"
    exit 0
fi

# Create safety backup of current database if it exists
SAFETY_BACKUP="./backups/pre-restore-$(date +"%Y%m%d_%H%M%S").db"
if [ -f "$TARGET_DB" ]; then
    echo ""
    echo -e "${GREEN}Step 1: Creating safety backup of existing database...${NC}"
    if cp "$TARGET_DB" "$SAFETY_BACKUP"; then
        echo -e "${GREEN}✓ Safety backup created: $SAFETY_BACKUP${NC}"
    else
        echo -e "${RED}❌ Failed to create safety backup${NC}"
        exit 1
    fi
else
    echo ""
    echo -e "${YELLOW}No existing database found at $TARGET_DB - skipping safety backup${NC}"
fi

# Decompress if needed
RESTORE_FILE="$BACKUP_FILE"
if [[ "$BACKUP_FILE" == *.gz ]]; then
    echo ""
    echo -e "${GREEN}Step 2: Decompressing backup...${NC}"
    TEMP_FILE="./backups/tmp-restore-$(date +"%Y%m%d_%H%M%S").db"
    if gunzip -c "$BACKUP_FILE" > "$TEMP_FILE"; then
        RESTORE_FILE="$TEMP_FILE"
        echo -e "${GREEN}✓ Decompressed to: $TEMP_FILE${NC}"
    else
        echo -e "${RED}❌ Decompression failed${NC}"
        rm -f "$TEMP_FILE"
        exit 1
    fi
fi

# Restore by copying file
echo ""
echo -e "${GREEN}Step 3: Restoring backup to target location...${NC}"
if cp "$RESTORE_FILE" "$TARGET_DB"; then
    echo -e "${GREEN}✓ Backup restored successfully${NC}"
else
    echo -e "${RED}❌ Restore FAILED${NC}"
    if [ -f "$SAFETY_BACKUP" ]; then
        echo -e "${YELLOW}Attempting to restore original database from safety backup...${NC}"
        if cp "$SAFETY_BACKUP" "$TARGET_DB"; then
            echo -e "${GREEN}✓ Original database restored${NC}"
        else
            echo -e "${RED}❌ CRITICAL: Could not restore original database${NC}"
        fi
    fi
    exit 1
fi

# Clean up temp file
if [[ "$RESTORE_FILE" == ./backups/tmp-restore-* ]]; then
    rm -f "$RESTORE_FILE"
fi

echo ""
echo -e "${GREEN}Step 4: Validating restore...${NC}"

if command -v sqlite3 > /dev/null; then
    sqlite3 "$TARGET_DB" <<EOF
.tables
SELECT COUNT(*) as customer_count FROM Customers;
SELECT COUNT(*) as product_count FROM Products;
SELECT COUNT(*) as sale_count FROM Sales;
EOF
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✓ SQLite validation passed${NC}"
    else
        echo -e "${YELLOW}⚠️  Validation warnings (check manually)${NC}"
    fi
else
    echo -e "${YELLOW}⚠️  sqlite3 not available - skipping automated validation${NC}"
fi

echo ""
echo -e "${GREEN}========================================${NC}"
echo -e "${GREEN}✅ Restore completed successfully!${NC}"
echo -e "${GREEN}========================================${NC}"
echo ""
if [ -f "$SAFETY_BACKUP" ]; then
    echo -e "${YELLOW}Safety backup saved at: $SAFETY_BACKUP${NC}"
fi
echo -e "${YELLOW}Next steps:${NC}"
echo -e "  1. Restart backend service"
echo -e "  2. Test critical flows (login, create invoice)"
echo -e "  3. Verify reports and balances"
echo ""

exit 0
