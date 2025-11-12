using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceChangeLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Expenses");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceFileName",
                table: "Purchases",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceFilePath",
                table: "Purchases",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Expenses",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "Expenses",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ExpenseCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ColorCode = table.Column<string>(type: "TEXT", maxLength: 7, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PriceChangeLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NewPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PriceDifference = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChangedBy = table.Column<int>(type: "INTEGER", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceChangeLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceChangeLogs_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PriceChangeLogs_Users_ChangedBy",
                        column: x => x.ChangedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CostPrice", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "ReorderLevel", "SellPrice", "Sku", "StockQty", "UnitType", "UpdatedAt" },
                values: new object[] { 75.00m, new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(4905), null, "Frozen chicken griller 1000gm per carton", "دجاج شواء مجمد 1000جم - كواليكو", "FROZEN CHICKEN GRILLER 1000GM - QUALIKO", 3, 86.00m, "CHK-GRL-001", 7m, "Carton", new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5104) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CostPrice", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "ReorderLevel", "SellPrice", "Sku", "StockQty", "UnitType", "UpdatedAt" },
                values: new object[] { 85.00m, new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5522), null, "Frozen chicken grillers 10x1200gms per carton", "دجاج شواء مجمد (10×1200جم) - فرانجوسول", "FROZEN CHICKEN GRILLERS (10X1200GMS)-FRANGOSUL", 3, 99.00m, "CHK-GRL-002", 5m, "Carton", new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5522) });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "ConversionToBase", "CostPrice", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "ReorderLevel", "SellPrice", "Sku", "StockQty", "UnitType", "UpdatedAt" },
                values: new object[,]
                {
                    { 3, 1m, 60.00m, new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5526), null, "Frozen chicken grillers 10x900gms per carton", "دجاج شواء مجمد (10×900جم) - سيدروب", "FROZEN CHICKEN GRILLERS (10X900GMS)-CEDROB", 3, 70.00m, "CHK-GRL-003", 1m, "Carton", new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5527) },
                    { 4, 1m, 125.00m, new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5530), null, "Frozen chicken breast skinless boneless 12kgs", "صدر دجاج مجمد بدون جلد/عظم - بركات 12كجم", "FROZEN CHICKEN BREAST S/L B/L - BARKAT 12KGS", 2, 145.00m, "CHK-BREAST-001", 1m, "Carton", new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5530) },
                    { 5, 1m, 28.00m, new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5534), null, "Frozen tapioca cuts 12x700gm per carton", "تأبيوكا مقطعة مجمدة - مالابار (12×700 جم)", "FROZEN-TAPIOCA CUTS-MALABAR (12X700 GM)", 3, 33.00m, "VEG-TAP-001", 4m, "Carton", new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5534) },
                    { 6, 1m, 250.00m, new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5537), null, "Frozen Indian bobby veal 18kg per carton", "لحم عجل هندي بوبي مجمد 18كجم - برايم جولد", "FROZEN INDIAN BOBBY VEAL 18KG- PRIME GOLD", 1, 275.00m, "BEEF-BOB-001", 1m, "Carton", new DateTime(2025, 11, 1, 12, 27, 35, 15, DateTimeKind.Utc).AddTicks(5538) }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_CategoryId",
                table: "Expenses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_CreatedBy",
                table: "Expenses",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCategories_Name",
                table: "ExpenseCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PriceChangeLogs_ChangedBy",
                table: "PriceChangeLogs",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PriceChangeLogs_ProductId",
                table: "PriceChangeLogs",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_ExpenseCategories_CategoryId",
                table: "Expenses",
                column: "CategoryId",
                principalTable: "ExpenseCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Users_CreatedBy",
                table: "Expenses",
                column: "CreatedBy",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_ExpenseCategories_CategoryId",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Users_CreatedBy",
                table: "Expenses");

            migrationBuilder.DropTable(
                name: "ExpenseCategories");

            migrationBuilder.DropTable(
                name: "PriceChangeLogs");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_CategoryId",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_CreatedBy",
                table: "Expenses");

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "InvoiceFileName",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "InvoiceFilePath",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Expenses");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Expenses",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CostPrice", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "ReorderLevel", "SellPrice", "Sku", "StockQty", "UnitType", "UpdatedAt" },
                values: new object[] { 15.00m, new DateTime(2025, 10, 29, 16, 3, 27, 331, DateTimeKind.Utc).AddTicks(2069), "صدر دجاج طازج", "Fresh chicken breast", "صدر دجاج", "Chicken Breast", 20, 18.00m, "CHK-001", 100m, "Kg", new DateTime(2025, 10, 29, 16, 3, 27, 331, DateTimeKind.Utc).AddTicks(2441) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CostPrice", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "ReorderLevel", "SellPrice", "Sku", "StockQty", "UnitType", "UpdatedAt" },
                values: new object[] { 25.00m, new DateTime(2025, 10, 29, 16, 3, 27, 331, DateTimeKind.Utc).AddTicks(3325), "لحم بقري مفروم طازج", "Fresh beef mince", "لحم بقري مفروم", "Beef Mince", 10, 30.00m, "BEEF-001", 50m, "Kg", new DateTime(2025, 10, 29, 16, 3, 27, 331, DateTimeKind.Utc).AddTicks(3326) });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 16, 3, 27, 330, DateTimeKind.Utc).AddTicks(4651));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 16, 3, 27, 330, DateTimeKind.Utc).AddTicks(4649));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 16, 3, 27, 330, DateTimeKind.Utc).AddTicks(4645));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 16, 3, 27, 330, DateTimeKind.Utc).AddTicks(4655));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 16, 3, 27, 330, DateTimeKind.Utc).AddTicks(4653));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 16, 3, 27, 330, DateTimeKind.Utc).AddTicks(4657));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 10, 29, 16, 3, 27, 330, DateTimeKind.Utc).AddTicks(3530));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 10, 29, 16, 3, 27, 328, DateTimeKind.Utc).AddTicks(7736), "$2a$11$DvT9eiS1VBVi9B5OMPRod.6R2RXZhVbsy8EZVKonQ4t.xY3ivjzf2" });
        }
    }
}
