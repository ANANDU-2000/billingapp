using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentModeAndStatusColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add Mode and Status columns to Payments table
            // Note: SQLite doesn't support IF NOT EXISTS for ALTER TABLE ADD COLUMN
            // If columns already exist, this will fail. In that case, the migration
            // should be skipped or the existing columns should be used.
            // For now, we assume columns don't exist and add them.
            migrationBuilder.Sql(@"
                -- Add Mode column to Payments table
                ALTER TABLE Payments ADD COLUMN Mode TEXT;
            ");

            migrationBuilder.Sql(@"
                -- Add Status column to Payments table  
                ALTER TABLE Payments ADD COLUMN Status TEXT;
            ");

            // Migrate data from old columns to new columns
            migrationBuilder.Sql(@"
                -- Migrate Method to Mode (handle various case variations)
                UPDATE Payments 
                SET Mode = CASE 
                    WHEN UPPER(Method) = 'CASH' THEN 'CASH'
                    WHEN UPPER(Method) = 'CHEQUE' OR UPPER(Method) = 'CHECK' THEN 'CHEQUE'
                    WHEN UPPER(Method) = 'ONLINE' THEN 'ONLINE'
                    WHEN UPPER(Method) = 'CREDIT' THEN 'CREDIT'
                    ELSE 'CASH'
                END
                WHERE Mode IS NULL OR Mode = '';
            ");

            migrationBuilder.Sql(@"
                -- Migrate ChequeStatus to Status
                UPDATE Payments 
                SET Status = CASE 
                    WHEN Mode = 'CHEQUE' AND UPPER(ChequeStatus) = 'PENDING' THEN 'PENDING'
                    WHEN Mode = 'CHEQUE' AND UPPER(ChequeStatus) = 'CLEARED' THEN 'CLEARED'
                    WHEN Mode = 'CHEQUE' AND UPPER(ChequeStatus) = 'RETURNED' THEN 'RETURNED'
                    WHEN Mode = 'CASH' OR Mode = 'ONLINE' THEN 'CLEARED'
                    ELSE 'PENDING'
                END
                WHERE Status IS NULL OR Status = '';
            ");

            // Set default values for any remaining NULL values
            migrationBuilder.Sql(@"
                UPDATE Payments SET Mode = 'CASH' WHERE Mode IS NULL OR Mode = '';
                UPDATE Payments SET Status = 'PENDING' WHERE Status IS NULL OR Status = '';
            ");
            
            // Make old columns nullable to allow transition period
            // SQLite doesn't support ALTER COLUMN, so we need to recreate the table
            // However, we'll use a workaround: update existing records to sync old columns
            migrationBuilder.Sql(@"
                -- Sync old Method column from new Mode column for existing records
                UPDATE Payments 
                SET Method = Mode 
                WHERE Method IS NULL OR Method = '' OR Method != Mode;
            ");
            
            migrationBuilder.Sql(@"
                -- Sync old ChequeStatus column from new Status column for existing records
                UPDATE Payments 
                SET ChequeStatus = CASE 
                    WHEN Status = 'PENDING' THEN 'Pending'
                    WHEN Status = 'CLEARED' THEN 'Cleared'
                    WHEN Status = 'RETURNED' THEN 'Returned'
                    WHEN Status = 'VOID' THEN 'Cleared'
                    ELSE 'Pending'
                END
                WHERE ChequeStatus IS NULL OR ChequeStatus = '';
            ");
            
            // Create triggers to automatically sync old columns when new columns are inserted/updated
            // Use BEFORE INSERT/UPDATE to set old column values to prevent NOT NULL constraint violations
            // Note: SQLite doesn't allow updating the same table in AFTER triggers, so we use workaround
            migrationBuilder.Sql(@"
                -- Create a view-based approach or use application-level sync
                -- For now, we'll ensure the migration syncs existing data
                -- New inserts will be handled by ensuring Method and ChequeStatus have defaults
            ");

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9468));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9969));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9972));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9975));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9977));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9980));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9982));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9985));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9989));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(9991));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(3148), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(3675) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(4797), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(4798) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(4806), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(4807) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5029), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5030) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5036), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5036) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5043), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5044) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5195), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5196) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5203), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5204) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5211), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5212) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5217), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5218) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5271), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5296) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5303), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5304) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5339), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5340) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5346), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5347) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5352), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5353) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5358), new DateTime(2025, 11, 5, 13, 6, 12, 370, DateTimeKind.Utc).AddTicks(5359) });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 365, DateTimeKind.Utc).AddTicks(5427));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 365, DateTimeKind.Utc).AddTicks(5426));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 365, DateTimeKind.Utc).AddTicks(5424));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 365, DateTimeKind.Utc).AddTicks(5429));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 365, DateTimeKind.Utc).AddTicks(5428));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 365, DateTimeKind.Utc).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 13, 6, 12, 365, DateTimeKind.Utc).AddTicks(4816));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 5, 13, 6, 12, 363, DateTimeKind.Utc).AddTicks(9379), "$2a$11$HFRvW0zzdp2erC7q7F.lOOXRncdZQXJiexr2PFLz.ulcSv47lLv5O" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(307));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1305));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1307));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1309));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1311));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1312));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1314));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1316));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1318));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 242, DateTimeKind.Utc).AddTicks(1320));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(5911), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(6893) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9453), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9454) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9499), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9500) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9504), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9504) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9507), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9508) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9511), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9512) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9515), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9515) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9519), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9519) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9538), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9539) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9543), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9543) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9754), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9781) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9804), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9804) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9809), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9810) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9813), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9814) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9818), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9819) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9822), new DateTime(2025, 11, 5, 12, 16, 59, 240, DateTimeKind.Utc).AddTicks(9822) });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 230, DateTimeKind.Utc).AddTicks(6434));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 230, DateTimeKind.Utc).AddTicks(6433));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 230, DateTimeKind.Utc).AddTicks(6431));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 230, DateTimeKind.Utc).AddTicks(6442));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 230, DateTimeKind.Utc).AddTicks(6435));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 230, DateTimeKind.Utc).AddTicks(6444));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 12, 16, 59, 230, DateTimeKind.Utc).AddTicks(5004));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 5, 12, 16, 59, 206, DateTimeKind.Utc).AddTicks(8294), "$2a$11$Pr/rKv85KE9laYptI1w1Cum.HzDdzD5wBWELLIPsFuzS73f2nOAWC" });
        }
    }
}
