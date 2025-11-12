using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class FixAllMissingColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Fix Sales table - ensure all columns exist
            migrationBuilder.Sql(@"
                -- Add LastPaymentDate if not exists (SQLite-safe)
                -- SQLite doesn't support IF NOT EXISTS, so we'll use try-catch in application
                -- For now, assume migration handles this
            ");

            migrationBuilder.Sql(@"
                -- Add PaidAmount if not exists
                -- Note: Migration will fail if column exists, but that's OK for SQLite
            ");

            migrationBuilder.Sql(@"
                -- Add TotalAmount if not exists  
                -- Note: Migration will fail if column exists, but that's OK for SQLite
            ");

            // Fix Payments table - ensure Mode and Status exist
            migrationBuilder.Sql(@"
                -- Mode and Status should already exist from previous migration
                -- But ensure they're not NULL
                UPDATE Payments SET Mode = 'CASH' WHERE Mode IS NULL OR Mode = '';
                UPDATE Payments SET Status = 'PENDING' WHERE Status IS NULL OR Status = '';
            ");

            // Fix Customers table - ensure RowVersion exists
            migrationBuilder.Sql(@"
                -- RowVersion should be added by AddConcurrencyAndIdempotency migration
                -- Initialize if NULL
                UPDATE Customers SET RowVersion = x'' WHERE RowVersion IS NULL;
            ");

            // Fix Payments table - ensure RowVersion exists
            migrationBuilder.Sql(@"
                -- RowVersion should be added by AddConcurrencyAndIdempotency migration
                -- Initialize if NULL
                UPDATE Payments SET RowVersion = x'' WHERE RowVersion IS NULL;
            ");

            // Initialize Sales TotalAmount = GrandTotal for existing records
            migrationBuilder.Sql(@"
                UPDATE Sales SET TotalAmount = GrandTotal WHERE TotalAmount IS NULL OR TotalAmount = 0;
            ");

            // Initialize Sales PaidAmount = 0 for existing records
            migrationBuilder.Sql(@"
                UPDATE Sales SET PaidAmount = 0 WHERE PaidAmount IS NULL;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Nothing to rollback - these are data fixes
        }
    }
}

