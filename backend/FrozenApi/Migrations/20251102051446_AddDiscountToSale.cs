using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddDiscountToSale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Discount",
                table: "Sales",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(8166), new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(8437) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9027), new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9028) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9033), new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9034) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9037), new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9038) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9041), new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9041) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9044), new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9045) });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(3987));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(3986));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(3983));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(3988));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(3987));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(3989));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(3280));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 535, DateTimeKind.Utc).AddTicks(3311), "$2a$11$MO9pFXFINTyZ9QdhMSU/6.OBUGPrlMF.3TQJ8BAuwxOsA6rHmg2oO" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discount",
                table: "Sales");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(4905), new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5104) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5522), new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5522) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5526), new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5527) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5530), new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5530) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5534), new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5534) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5537), new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5538) });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(1434));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(1434));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(1433));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(1436));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(1435));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(1437));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(964));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 1, 12, 27, 35, 14, DateTimeKind.Utc).AddTicks(753), "$2a$11$f7hGR4LnRwm2DlBGwWECWuU1Bqf6AFf6Rxcrm8ifEc/BKkwNJf2ti" });
        }
    }
}
