/*
Purpose: Program.cs - Main entry point for ASP.NET Core application
Author: AI Assistant
Date: 2024
*/
using Microsoft.EntityFrameworkCore;
using FrozenApi.Data;
using FrozenApi.Services;
using FrozenApi.Helpers;
using FrozenApi.Models;
using BCrypt.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Configure logging early for better visibility
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Create logger for startup logging
var logger = LoggerFactory.Create(config => config.AddConsole().AddDebug()).CreateLogger("Startup");

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database - SQLite only (simplified deployment)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    logger.LogWarning("Missing ConnectionStrings:DefaultConnection. Defaulting to Data Source=frozen_billing.db");
    connectionString = "Data Source=frozen_billing.db";
}

if (!connectionString.Contains("Data Source", StringComparison.OrdinalIgnoreCase))
{
    logger.LogWarning("ConnectionStrings:DefaultConnection should be a SQLite connection string (e.g., Data Source=frozen_billing.db). Using configured value as-is.");
}

// SQLite - Use absolute path and better connection options
var dbPath = connectionString.Replace("Data Source=", "", StringComparison.OrdinalIgnoreCase).Trim();
if (string.IsNullOrWhiteSpace(dbPath))
{
    dbPath = "frozen_billing.db";
}
if (!Path.IsPathRooted(dbPath))
{
    // Relative path - make it absolute relative to the application directory
    var appDirectory = AppDomain.CurrentDomain.BaseDirectory;
    dbPath = Path.Combine(appDirectory, dbPath);
}

// SQLite connection string with better concurrency options
var sqliteConnectionString = $"Data Source={dbPath};Cache=Shared;";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(sqliteConnectionString, sqliteOptions =>
    {
        sqliteOptions.CommandTimeout(60); // Increase timeout to 60 seconds
    });
    options.ConfigureWarnings(w =>
        w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
});

logger.LogInformation("SQLite database path: {DbPath}", dbPath);

// Ensure database directory exists
var dbDirectory = Path.GetDirectoryName(dbPath);
if (!string.IsNullOrEmpty(dbDirectory) && !Directory.Exists(dbDirectory))
{
    Directory.CreateDirectory(dbDirectory);
    logger.LogInformation("Created database directory: {DbDirectory}", dbDirectory);
}

// Security Services
builder.Services.AddSecurityServices(builder.Configuration);

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IExcelImportService, ExcelImportService>();
builder.Services.AddScoped<IInvoiceTemplateService, InvoiceTemplateService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IBackupService, BackupService>();
builder.Services.AddScoped<IComprehensiveBackupService, ComprehensiveBackupService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IReturnService, ReturnService>();
builder.Services.AddScoped<IProfitService, ProfitService>();
builder.Services.AddScoped<IStockAdjustmentService, StockAdjustmentService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddScoped<IProductSeedService, ProductSeedService>();
builder.Services.AddScoped<IResetService, ResetService>();
builder.Services.AddScoped<IInvoiceNumberService, InvoiceNumberService>();
builder.Services.AddScoped<IValidationService, ValidationService>();
builder.Services.AddScoped<IBalanceService, BalanceService>();

// Background services
builder.Services.AddHostedService<DailyBackupScheduler>();
builder.Services.AddHostedService<AlertCheckBackgroundService>();

var app = builder.Build();

// Get logger from app services
var appLogger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Application");

// Configure URLs - Support Render deployment (PORT env var) and local development
app.Urls.Clear();
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port) && int.TryParse(port, out int portNumber))
{
    // Render deployment - bind to 0.0.0.0:PORT
    app.Urls.Add($"http://0.0.0.0:{portNumber}");
    appLogger.LogInformation("Server configured to listen on port {Port} (0.0.0.0:{Port})", portNumber, portNumber);
}
else
{
    // Local development - use default port
    app.Urls.Add("http://localhost:5000");
    appLogger.LogInformation("Server configured to listen on http://localhost:5000");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve static files from wwwroot/uploads (for logo and other uploads)
var uploadsPath = Path.Combine(builder.Environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

// Only enforce HTTPS in non-development environments to simplify local dev
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// CORS MUST be before authentication/authorization
app.UseCors(app.Environment.IsDevelopment() ? "Development" : "Production");

// Security middleware (includes rate limiting and security headers)
app.UseSecurityMiddleware(app.Environment);

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// CORS diagnostic endpoint (anonymous for debugging)
app.MapGet("/api/cors-check", (HttpContext context) =>
{
    var allowedOriginsEnv = Environment.GetEnvironmentVariable("ALLOWED_ORIGINS");
    var allowedOriginsConfig = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
    
    return new
    {
        corsEnabled = true,
        environment = builder.Environment.EnvironmentName,
        corsPolicy = builder.Environment.IsDevelopment() ? "Development" : "Production",
        envVariable = allowedOriginsEnv ?? "Not Set",
        configOrigins = allowedOriginsConfig ?? Array.Empty<string>(),
        requestOrigin = context.Request.Headers["Origin"].ToString(),
        timestamp = DateTime.UtcNow
    };
}).AllowAnonymous();

// Database initialization - run in background, don't block server startup
_ = Task.Run(async () =>
{
    await Task.Delay(2000); // Wait 2 seconds for server to start
    using (var scope = app.Services.CreateScope())
    {
        var initLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInit");
        try
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            
            // Enable WAL mode for SQLite BEFORE any operations
            if (context.Database.IsSqlite())
            {
                try
                {
                    context.Database.ExecuteSqlRaw("PRAGMA journal_mode=WAL;");
                    initLogger.LogInformation("SQLite WAL mode enabled");
                }
                catch (Exception walEx)
                {
                    initLogger.LogWarning(walEx, "Could not enable WAL mode");
                }
            }
            
            // Create performance indexes for large datasets (100K+ records)
            try
            {
                initLogger.LogInformation("Creating performance indexes...");
                
                // Try multiple paths to find the SQL file (works in both local and Docker environments)
                var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                var possiblePaths = new[]
                {
                    Path.Combine(baseDirectory, "Migrations", "AddPerformanceIndexes.sql"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Migrations", "AddPerformanceIndexes.sql"),
                    Path.Combine(baseDirectory, "..", "Migrations", "AddPerformanceIndexes.sql"),
                    Path.Combine(baseDirectory, "..", "..", "Migrations", "AddPerformanceIndexes.sql")
                };
                
                string? indexSql = null;
                string? foundPath = null;
                
                foreach (var path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        foundPath = path;
                        indexSql = await File.ReadAllTextAsync(path);
                        break;
                    }
                }
                
                if (!string.IsNullOrEmpty(indexSql))
                {
                    initLogger.LogInformation("Found index SQL file at: {Path}", foundPath);
                    // Execute each CREATE INDEX statement separately (SQLite doesn't support multi-statement in one call)
                    var statements = indexSql.Split(';', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s) && s.StartsWith("CREATE INDEX", StringComparison.OrdinalIgnoreCase));
                    
                    foreach (var statement in statements)
                    {
                        try
                        {
                            await context.Database.ExecuteSqlRawAsync(statement);
                        }
                        catch (Exception idxEx)
                        {
                            // Index might already exist, ignore
                            if (!idxEx.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                            {
                                initLogger.LogWarning(idxEx, "Index creation warning");
                            }
                        }
                    }
                    initLogger.LogInformation("Performance indexes created/verified");
                }
                else
                {
                    initLogger.LogWarning("Index SQL file not found. Searched paths: {Paths}", string.Join(", ", possiblePaths));
                }
            }
            catch (Exception idxEx)
            {
                initLogger.LogWarning(idxEx, "Index creation skipped (file not found or error)");
            }
            
            // Apply pending migrations FIRST (before any operations)
            try
            {
                initLogger.LogInformation("Checking for pending migrations...");
                var pending = context.Database.GetPendingMigrations().ToList();
                if (pending.Any())
                {
                    initLogger.LogInformation("Found {Count} pending migration(s): {Migrations}", pending.Count, string.Join(", ", pending));
                    initLogger.LogInformation("Applying migrations...");
                    
                    // Use async method properly
                    await context.Database.MigrateAsync();
                    initLogger.LogInformation("Database migrations applied successfully");
                }
                else
                {
                    initLogger.LogInformation("All migrations are up to date");
                }
            }
            catch (Exception ex)
            {
                initLogger.LogError(ex, "Migration error: {Message}", ex.Message);
                if (ex.InnerException != null)
                {
                    initLogger.LogError("Inner exception: {Message}", ex.InnerException.Message);
                }
                
                // Try to fix missing columns as fallback
                initLogger.LogInformation("Attempting to fix missing columns...");
                try
                {
                    await FrozenApi.Helpers.DatabaseFixer.FixMissingColumnsAsync(context);
                }
                catch (Exception fixEx)
                {
                    initLogger.LogWarning(fixEx, "Column fix failed");
                }
            }
            
            // Ensure Alerts table exists (create if migration didn't run)
            try
            {
                if (context.Database.IsSqlite())
                {
                    // Check if table exists by trying to query it
                    try
                    {
                        await context.Database.ExecuteSqlRawAsync("SELECT COUNT(*) FROM Alerts LIMIT 1;");
                        initLogger.LogInformation("Alerts table exists");
                    }
                    catch
                    {
                        // Table doesn't exist, create it
                        initLogger.LogInformation("Creating Alerts table...");
                        await context.Database.ExecuteSqlRawAsync(@"
                            CREATE TABLE IF NOT EXISTS Alerts (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Type TEXT NOT NULL,
                                Title TEXT NOT NULL,
                                Message TEXT,
                                Severity TEXT NOT NULL DEFAULT 'Medium',
                                CreatedAt TEXT NOT NULL,
                                IsRead INTEGER NOT NULL DEFAULT 0,
                                IsResolved INTEGER NOT NULL DEFAULT 0,
                                ResolvedBy INTEGER,
                                ResolvedAt TEXT,
                                Metadata TEXT,
                                ReadAt TEXT,
                                FOREIGN KEY (ResolvedBy) REFERENCES Users(Id)
                            );
                        ");
                        await context.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS IX_Alerts_Type ON Alerts(Type);");
                        await context.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS IX_Alerts_IsRead ON Alerts(IsRead);");
                        await context.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS IX_Alerts_IsResolved ON Alerts(IsResolved);");
                        await context.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS IX_Alerts_CreatedAt ON Alerts(CreatedAt);");
                        initLogger.LogInformation("Alerts table created successfully");
                    }
                }
            }
            catch (Exception ex)
            {
                initLogger.LogWarning(ex, "Alerts table check/creation failed (non-critical)");
            }
            
            // ALWAYS run column fixer as safety net (handles existing columns gracefully)
            // This ensures all required columns exist even if migrations fail
            try
            {
                initLogger.LogInformation("Running database column fixer...");
                await FrozenApi.Helpers.DatabaseFixer.FixMissingColumnsAsync(context);
                initLogger.LogInformation("Database column fixer completed");
            }
            catch (Exception ex)
            {
                initLogger.LogError(ex, "Column fixer error: {Message}", ex.Message);
                if (ex.InnerException != null)
                {
                    initLogger.LogError("Inner exception: {Message}", ex.InnerException.Message);
                }
            }
            
            // Check if database can connect (after migrations)
            if (!context.Database.CanConnect())
            {
                initLogger.LogWarning("Cannot connect to database after migrations. This may indicate a problem.");
            }
            else
            {
                initLogger.LogInformation("Database connection verified");
            }

            // ALWAYS seed/update default users - critical for deployment
            // This ensures admin user exists with correct password even if migrations seeded it differently
            try
            {
                initLogger.LogInformation("Ensuring default users exist with correct passwords...");
                var allUsers = await context.Users.ToListAsync();
                var adminEmail = "admin@starplus.com".ToLowerInvariant();
                var staffEmail = "staff@starplus.com".ToLowerInvariant();
                
                // Admin user - create or update
                var adminUser = allUsers.FirstOrDefault(u => (u.Email ?? string.Empty).Trim().ToLowerInvariant() == adminEmail);
                var correctAdminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
                
                if (adminUser == null)
                {
                    // Create new admin user
                    adminUser = new User
                    {
                        Name = "Admin",
                        Email = "admin@starplus.com",
                        PasswordHash = correctAdminPasswordHash,
                        Role = UserRole.Admin,
                        CreatedAt = DateTime.UtcNow
                    };
                    context.Users.Add(adminUser);
                    initLogger.LogInformation("Created default admin user");
                }
                else
                {
                    // Update existing admin user password to ensure it's correct
                    var testPassword = BCrypt.Net.BCrypt.Verify("Admin123!", adminUser.PasswordHash);
                    if (!testPassword)
                    {
                        adminUser.PasswordHash = correctAdminPasswordHash;
                        initLogger.LogInformation("Updated admin user password to ensure correct hash");
                    }
                    else
                    {
                        initLogger.LogInformation("Admin user exists with correct password");
                    }
                }

                // Staff user - create or update
                var staffUser = allUsers.FirstOrDefault(u => (u.Email ?? string.Empty).Trim().ToLowerInvariant() == staffEmail);
                var correctStaffPasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff123!");
                
                if (staffUser == null)
                {
                    // Create new staff user
                    staffUser = new User
                    {
                        Name = "Staff",
                        Email = "staff@starplus.com",
                        PasswordHash = correctStaffPasswordHash,
                        Role = UserRole.Staff,
                        CreatedAt = DateTime.UtcNow
                    };
                    context.Users.Add(staffUser);
                    initLogger.LogInformation("Created default staff user");
                }
                else
                {
                    // Update existing staff user password to ensure it's correct
                    var testPassword = BCrypt.Net.BCrypt.Verify("Staff123!", staffUser.PasswordHash);
                    if (!testPassword)
                    {
                        staffUser.PasswordHash = correctStaffPasswordHash;
                        initLogger.LogInformation("Updated staff user password to ensure correct hash");
                    }
                    else
                    {
                        initLogger.LogInformation("Staff user exists with correct password");
                    }
                }

                // Save all changes
                await context.SaveChangesAsync();
                
                // Verify admin user can login - reload users after save to get updated data
                var updatedUsers = await context.Users.ToListAsync();
                var verifyAdmin = updatedUsers.FirstOrDefault(u => 
                    (u.Email ?? string.Empty).Trim().ToLowerInvariant() == adminEmail);
                if (verifyAdmin != null)
                {
                    var canLogin = BCrypt.Net.BCrypt.Verify("Admin123!", verifyAdmin.PasswordHash);
                    if (canLogin)
                    {
                        initLogger.LogInformation("✅ Admin user verified - login should work with: admin@starplus.com / Admin123!");
                    }
                    else
                    {
                        initLogger.LogError("❌ Admin user password verification failed - this is a critical error!");
                    }
                }
                else
                {
                    initLogger.LogError("❌ Admin user not found after seeding - this is a critical error!");
                }
            }
            catch (Exception ex)
            {
                initLogger.LogError(ex, "❌ CRITICAL: User seeding failed - admin login will not work!");
            }

            // Seed products from Excel files (if database is empty or has few products)
            try
            {
                initLogger.LogInformation("Checking if product seeding is needed...");
                var productSeedService = scope.ServiceProvider.GetRequiredService<IProductSeedService>();
                await productSeedService.SeedProductsFromExcelAsync();
                initLogger.LogInformation("Product seeding check completed");
            }
            catch (Exception ex)
            {
                initLogger.LogWarning(ex, "Product seeding failed (non-critical - products can be imported manually)");
            }
        }
        catch (Exception ex)
        {
            initLogger.LogError(ex, "Database initialization error");
        }
    }
});

// Start the server
appLogger.LogInformation("Starting server...");
appLogger.LogInformation("Swagger UI available at: {SwaggerUrl}", app.Urls.FirstOrDefault() + "/swagger");
app.Run();


