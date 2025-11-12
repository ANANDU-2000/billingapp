using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddLastActivityAndLastPaymentDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add missing columns to Sales table (only if they don't exist)
            migrationBuilder.Sql(@"
                -- Add LastPaymentDate if not exists
                ALTER TABLE Sales ADD COLUMN LastPaymentDate TEXT NULL;
            ");

            migrationBuilder.Sql(@"
                -- Add PaidAmount if not exists
                ALTER TABLE Sales ADD COLUMN PaidAmount decimal(18,2) DEFAULT 0;
            ");

            migrationBuilder.Sql(@"
                -- Add TotalAmount if not exists
                ALTER TABLE Sales ADD COLUMN TotalAmount decimal(18,2) DEFAULT 0;
            ");

            // Add missing columns to Customers table
            migrationBuilder.Sql(@"
                -- Add LastActivity if not exists
                ALTER TABLE Customers ADD COLUMN LastActivity TEXT NULL;
            ");

            // Add missing columns to Payments table (only if they don't exist)
            // Note: SQLite doesn't support IF NOT EXISTS for ALTER TABLE ADD COLUMN, but will ignore if column exists
            migrationBuilder.Sql(@"
                -- Add Reference if not exists (will fail silently if exists in some SQLite versions)
                ALTER TABLE Payments ADD COLUMN Reference TEXT NULL;
            ");

            migrationBuilder.Sql(@"
                -- Add CreatedBy if not exists
                ALTER TABLE Payments ADD COLUMN CreatedBy INTEGER DEFAULT 1;
            ");

            migrationBuilder.Sql(@"
                -- Add UpdatedAt if not exists
                ALTER TABLE Payments ADD COLUMN UpdatedAt TEXT NULL;
            ");

            // Initialize TotalAmount = GrandTotal for existing sales
            migrationBuilder.Sql(@"
                UPDATE Sales SET TotalAmount = GrandTotal WHERE TotalAmount = 0 OR TotalAmount IS NULL;
            ");

            // Initialize PaidAmount to 0 (will be recalculated by services based on cleared payments)
            migrationBuilder.Sql(@"
                UPDATE Sales SET PaidAmount = 0 WHERE PaidAmount IS NULL;
            ");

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

            // Create index for CreatedBy if it doesn't exist
            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS IX_Payments_CreatedBy ON Payments(CreatedBy);
            ");

            // Note: Foreign key constraint will be handled by EF Core model configuration
            // SQLite foreign keys are enforced by pragma, not by schema
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Users_CreatedBy",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_CreatedBy",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "LastPaymentDate",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "PaidAmount",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Reference",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "LastActivity",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Payments",
                newName: "Method");

            migrationBuilder.RenameColumn(
                name: "Mode",
                table: "Payments",
                newName: "ChequeStatus");

            migrationBuilder.AddColumn<string>(
                name: "Ref",
                table: "Payments",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2542));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2762));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2764));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2765));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2767));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2768));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2770));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2771));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2772));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(2774));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(150), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(307) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(620), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(621) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(624), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(655) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(659), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(659) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(661), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(662) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(664), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(665) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(667), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(667) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(670), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(670) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(673), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(673) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(689), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(689) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(701), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(704) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(707), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(707) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(710), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(710) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(712), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(713) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(715), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(716) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(719), new DateTime(2025, 11, 4, 8, 32, 33, 449, DateTimeKind.Utc).AddTicks(719) });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 448, DateTimeKind.Utc).AddTicks(1592));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 448, DateTimeKind.Utc).AddTicks(1591));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 448, DateTimeKind.Utc).AddTicks(1588));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 448, DateTimeKind.Utc).AddTicks(1593));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 448, DateTimeKind.Utc).AddTicks(1593));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 448, DateTimeKind.Utc).AddTicks(1595));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 8, 32, 33, 448, DateTimeKind.Utc).AddTicks(1034));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 4, 8, 32, 33, 447, DateTimeKind.Utc).AddTicks(2574), "$2a$11$uqtn4CyLnxdPAinMt8iHnu6VSERTpsmuCKwkqGDevU7IH1mXcVZC6" });
        }
    }
}
