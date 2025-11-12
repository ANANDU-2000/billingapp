# ==============================================================================
# StarPlus POS - Database Backup Script (PowerShell)
# ==============================================================================
# Purpose: Create SQLite backup with automatic rotation
# Usage: .\create_backup.ps1 [-DatabasePath "backend\FrozenApi\frozen_billing.db"]
# ==============================================================================

param(
    [string]$DatabasePath = "backend\FrozenApi\frozen_billing.db",
    [int]$RetentionDays = 30
)

$ErrorActionPreference = "Stop"

# Configuration
$BackupDir = ".\backups"
$Timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$BackupFile = Join-Path $BackupDir "starplus-db-$Timestamp.db"
$LogFile = Join-Path $BackupDir "backup.log"

# Create backup directory
if (-not (Test-Path $BackupDir)) {
    New-Item -ItemType Directory -Path $BackupDir | Out-Null
}

# Log function
function Write-Log {
    param([string]$Message)
    $LogMessage = "[$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')] $Message"
    Add-Content -Path $LogFile -Value $LogMessage
    Write-Host $LogMessage
}

Write-Log "========================================"
Write-Log "Starting database backup"
Write-Log "Database file: $DatabasePath"
Write-Log "========================================"

# Validate database file
if (-not (Test-Path $DatabasePath)) {
    Write-Host "❌ ERROR: SQLite database not found at $DatabasePath" -ForegroundColor Red
    Write-Host "Pass the correct path using -DatabasePath parameter." -ForegroundColor Red
    exit 1
}

# Create backup by copying file
Write-Host "📦 Creating backup..." -ForegroundColor Green
try {
    Copy-Item -Path $DatabasePath -Destination $BackupFile -Force
    
    $BackupSize = (Get-Item $BackupFile).Length / 1MB
    $BackupSizeMB = [math]::Round($BackupSize, 2)
    Write-Log "✅ Backup created successfully: $BackupFile ($BackupSizeMB MB)"
    Write-Host "✅ Backup created: $BackupFile ($BackupSizeMB MB)" -ForegroundColor Green
}
catch {
    Write-Log "❌ Backup FAILED: $_"
    Write-Host "❌ Backup FAILED: $_" -ForegroundColor Red
    exit 1
}

# Compress backup using Windows compression
Write-Host "🗜️  Compressing backup..." -ForegroundColor Green
try {
    $CompressedFile = "$BackupFile.zip"
    Compress-Archive -Path $BackupFile -DestinationPath $CompressedFile -Force
    Remove-Item $BackupFile  # Remove uncompressed file
    
    $CompressedSize = (Get-Item $CompressedFile).Length / 1MB
    $CompressedSizeMB = [math]::Round($CompressedSize, 2)
    Write-Log "✅ Backup compressed: $CompressedFile ($CompressedSizeMB MB)"
    Write-Host "✅ Compressed: $CompressedFile ($CompressedSizeMB MB)" -ForegroundColor Green
}
catch {
    Write-Log "⚠️  Compression failed: $_"
    Write-Host "⚠️  Compression failed, keeping uncompressed backup" -ForegroundColor Yellow
}

# Delete old backups
Write-Host "🗑️  Cleaning old backups (retention: $RetentionDays days)..." -ForegroundColor Green
$CutoffDate = (Get-Date).AddDays(-$RetentionDays)
$OldBackups = Get-ChildItem -Path $BackupDir -Filter "starplus-db-*.db*" |  Where-Object { $_.LastWriteTime -lt $CutoffDate }

if ($OldBackups) {
    foreach ($OldFile in $OldBackups) {
        Remove-Item $OldFile.FullName -Force
        Write-Log "🗑️  Deleted old backup: $($OldFile.Name)"
        Write-Host "🗑️  Deleted: $($OldFile.Name)" -ForegroundColor Yellow
    }
}
else {
    Write-Log "ℹ️  No old backups to delete"
    Write-Host "ℹ️  No old backups to delete" -ForegroundColor Green
}

# Count remaining backups
$BackupCount = (Get-ChildItem -Path $BackupDir -Filter "starplus-db-*.db*").Count
Write-Log "📊 Total backups: $BackupCount"
Write-Host "📊 Total backups: $BackupCount" -ForegroundColor Green

Write-Log "========================================"
Write-Log "Backup completed successfully"
Write-Log "========================================"
Write-Host "✅ Backup process complete!" -ForegroundColor Green

exit 0

