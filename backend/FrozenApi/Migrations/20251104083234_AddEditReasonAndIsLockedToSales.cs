using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddEditReasonAndIsLockedToSales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EditReason",
                table: "Sales",
                type: "TEXT",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLocked",
                table: "Sales",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockedAt",
                table: "Sales",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Sales",
                type: "BLOB",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[] { 0 });

            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "Sales",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "InvoiceVersions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SaleId = table.Column<int>(type: "INTEGER", nullable: false),
                    VersionNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedById = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataJson = table.Column<string>(type: "TEXT", nullable: false),
                    EditReason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    DiffSummary = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceVersions_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvoiceVersions_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Sales_CreatedAt",
                table: "Sales",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_IsLocked",
                table: "Sales",
                column: "IsLocked");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceVersions_CreatedById",
                table: "InvoiceVersions",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceVersions_SaleId",
                table: "InvoiceVersions",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceVersions_SaleId_VersionNumber",
                table: "InvoiceVersions",
                columns: new[] { "SaleId", "VersionNumber" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvoiceVersions");

            migrationBuilder.DropIndex(
                name: "IX_Sales_CreatedAt",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Sales_IsLocked",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "EditReason",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "LockedAt",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "Sales");

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(158));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(319));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(321));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(323));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(324));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(325));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(327));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(329));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(330));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 107, DateTimeKind.Utc).AddTicks(332));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(7832), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(7972) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8270), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8270) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8274), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8274) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8277), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8277) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8279), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8280) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8282), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8282) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8285), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8285) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8298), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8299) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8334), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8334) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8336), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8337) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8352), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8355) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8357), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8358) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8360), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8360) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8364), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8364) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8366), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8367) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8369), new DateTime(2025, 11, 4, 3, 57, 31, 106, DateTimeKind.Utc).AddTicks(8369) });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 105, DateTimeKind.Utc).AddTicks(9984));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 105, DateTimeKind.Utc).AddTicks(9983));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 105, DateTimeKind.Utc).AddTicks(9982));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 105, DateTimeKind.Utc).AddTicks(9986));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 105, DateTimeKind.Utc).AddTicks(9985));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 105, DateTimeKind.Utc).AddTicks(9986));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 4, 3, 57, 31, 105, DateTimeKind.Utc).AddTicks(9574));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 4, 3, 57, 31, 105, DateTimeKind.Utc).AddTicks(1788), "$2a$11$VzPLKHYFmgeIz7ob8cNA7eCZAlWBFbPBL1nOEkvNI9OuIDrr/fNJy" });
        }
    }
}
