/*
Purpose: Backup service for data backup and restore
Author: AI Assistant
Date: 2024
*/
using Microsoft.EntityFrameworkCore;
using FrozenApi.Data;
using FrozenApi.Models;

namespace FrozenApi.Services
{
    public interface IBackupService
    {
        Task<string> CreateBackupAsync();
        Task<bool> RestoreBackupAsync(string backupPath);
        Task<List<string>> GetBackupFilesAsync();
        Task<bool> DeleteBackupAsync(string fileName);
    }

    public class BackupService : IBackupService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly string _backupDirectory;

        public BackupService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _backupDirectory = Path.Combine(Directory.GetCurrentDirectory(), "backups");
            
            if (!Directory.Exists(_backupDirectory))
            {
                Directory.CreateDirectory(_backupDirectory);
            }
        }

        public async Task<string> CreateBackupAsync()
        {
            try
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var fileName = $"backup_{timestamp}.db";
                var filePath = Path.Combine(_backupDirectory, fileName);

                // Get connection string and resolve SQLite database path
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("Database connection string not found");
                }

                var dbPath = connectionString.Contains("Data Source", StringComparison.OrdinalIgnoreCase)
                    ? connectionString.Split(';').FirstOrDefault(p => p.StartsWith("Data Source", StringComparison.OrdinalIgnoreCase))?.Split('=')[1]
                    : null;

                if (string.IsNullOrWhiteSpace(dbPath))
                {
                    throw new InvalidOperationException("SQLite database path not found in connection string");
                }

                var fullDbPath = Path.IsPathRooted(dbPath)
                    ? dbPath
                    : Path.Combine(Directory.GetCurrentDirectory(), dbPath);

                if (!File.Exists(fullDbPath))
                {
                    throw new InvalidOperationException($"Database file not found: {fullDbPath}");
                }

                // Copy database file
                await Task.Run(() => File.Copy(fullDbPath, filePath, true));

                // Create audit log
                var auditLog = new AuditLog
                {
                    UserId = 1, // System user
                    Action = "Backup Created",
                    Details = $"Backup file: {fileName}",
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                return fileName;
            }
            catch (Exception ex)
            {
                // Log error
                var auditLog = new AuditLog
                {
                    UserId = 1, // System user
                    Action = "Backup Failed",
                    Details = $"Error: {ex.Message}",
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                throw;
            }
        }

        public async Task<bool> RestoreBackupAsync(string backupPath)
        {
            try
            {
                var fullPath = Path.Combine(_backupDirectory, backupPath);
                if (!File.Exists(fullPath))
                {
                    return false;
                }

                // Get connection string
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("Database connection string not found");
                }

                var dbPath = connectionString.Contains("Data Source", StringComparison.OrdinalIgnoreCase)
                    ? connectionString.Split(';').FirstOrDefault(p => p.StartsWith("Data Source", StringComparison.OrdinalIgnoreCase))?.Split('=')[1]
                    : null;

                if (string.IsNullOrWhiteSpace(dbPath))
                {
                    throw new InvalidOperationException("SQLite database path not found");
                }

                var fullDbPath = Path.IsPathRooted(dbPath)
                    ? dbPath
                    : Path.Combine(Directory.GetCurrentDirectory(), dbPath);

                // Backup current database first
                if (File.Exists(fullDbPath))
                {
                    var currentBackup = $"{fullDbPath}.pre_restore_{DateTime.Now:yyyyMMddHHmmss}";
                    File.Copy(fullDbPath, currentBackup, true);
                }

                // Restore from backup
                await Task.Run(() => File.Copy(fullPath, fullDbPath, true));

                // Create audit log
                var auditLog = new AuditLog
                {
                    UserId = 1, // System user
                    Action = "Backup Restored",
                    Details = $"Restored from: {backupPath}",
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                // Log error
                var auditLog = new AuditLog
                {
                    UserId = 1, // System user
                    Action = "Backup Restore Failed",
                    Details = $"Error: {ex.Message}",
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                return false;
            }
        }

        public Task<List<string>> GetBackupFilesAsync()
        {
            var dbFiles = Directory.GetFiles(_backupDirectory, "backup_*.db")
                .Select(Path.GetFileName)
                .Where(f => f != null)
                .Cast<string>()
                .OrderByDescending(f => f)
                .ToList();

            return Task.FromResult(dbFiles);
        }

        public async Task<bool> DeleteBackupAsync(string fileName)
        {
            try
            {
                var fullPath = Path.Combine(_backupDirectory, fileName);
                if (!File.Exists(fullPath))
                {
                    return false;
                }

                File.Delete(fullPath);

                // Create audit log
                var auditLog = new AuditLog
                {
                    UserId = 1, // System user
                    Action = "Backup Deleted",
                    Details = $"Deleted file: {fileName}",
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

