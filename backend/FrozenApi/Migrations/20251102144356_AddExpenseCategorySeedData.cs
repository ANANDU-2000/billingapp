using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddExpenseCategorySeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ExpenseCategories",
                columns: new[] { "Id", "ColorCode", "CreatedAt", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "#EF4444", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9503), true, "Rent" },
                    { 2, "#F59E0B", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9714), true, "Utilities" },
                    { 3, "#3B82F6", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9717), true, "Staff Salary" },
                    { 4, "#8B5CF6", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9718), true, "Marketing" },
                    { 5, "#14B8A6", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9720), true, "Fuel" },
                    { 6, "#F97316", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9721), true, "Delivery" },
                    { 7, "#EC4899", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9723), true, "Food" },
                    { 8, "#6366F1", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9725), true, "Maintenance" },
                    { 9, "#10B981", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9726), true, "Insurance" },
                    { 10, "#6B7280", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9728), true, "Other" }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(5335), "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(5646) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6166), "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6167) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6173), "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6173) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6177), "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6177) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6209), "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6210) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6214), "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6215) });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "ConversionToBase", "CostPrice", "CreatedAt", "DescriptionAr", "DescriptionEn", "NameAr", "NameEn", "ReorderLevel", "SellPrice", "Sku", "StockQty", "UnitType", "UpdatedAt" },
                values: new object[,]
                {
                    { 7, 1m, 250.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6218), null, "Veal leg", "لحم عجل ساق أمين", "VEAL LEG AMEEN", 5, 305.00m, "MEAT-VEAL-001", 15m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6219) },
                    { 8, 1m, 75.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6223), null, "Hamoor fillet", "هامور فيليه", "HAMOOR FILLET", 5, 88.00m, "SEA-HAMOOR-001", 20m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6223) },
                    { 9, 1m, 85.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6226), null, "1200 gm chicken", "دجاج 1200 جم", "1200 GM CKN", 10, 98.00m, "CHK-1200GM-001", 30m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6227) },
                    { 10, 1m, 95.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6231), null, "1300 gm chicken", "دجاج 1300 جم", "1300 GM CKN", 10, 112.00m, "CHK-1300GM-001", 25m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6231) },
                    { 11, 1m, 150.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6248), null, "Chicken breast 12kg", "صدر 12 كجم", "BREAST 12KG", 5, 179.00m, "CHK-BREAST-12KG", 12m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6286) },
                    { 12, 1m, 45.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6291), null, "Mumtaz butter", "زبدة ممتاز", "MUMTAZ BUTTER", 10, 56.00m, "DAIRY-BUTTER-001", 40m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6291) },
                    { 13, 1m, 115.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6295), null, "Chicken breast 12kg aroura", "صدر 12 كجم أورورا", "BREAST 12KG AROURA", 5, 140.00m, "CHK-BREAST-AROURA", 18m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6295) },
                    { 14, 1m, 150.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6298), null, "Meat mince", "لحم مفروم", "MEAT MINCE", 5, 180.00m, "MEAT-MINCE-001", 15m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6299) },
                    { 15, 1m, 75.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6302), null, "1000 gm chicken", "دجاج 1000 جم", "1000GM CKN", 10, 88.00m, "CHK-1000GM-001", 35m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6303) },
                    { 16, 1m, 85.00m, new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6306), null, "Rose hotdog", "هوت دوغ روز", "ROSE HOTDOG", 10, 103.00m, "FOOD-HOTDOG-001", 45m, "CRTN", new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6307) }
                });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 930, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 930, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 930, DateTimeKind.Utc).AddTicks(5397));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 930, DateTimeKind.Utc).AddTicks(5402));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 930, DateTimeKind.Utc).AddTicks(5401));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 930, DateTimeKind.Utc).AddTicks(5403));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 930, DateTimeKind.Utc).AddTicks(4203));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 928, DateTimeKind.Utc).AddTicks(7499), "$2a$11$duZZqHhVuXVnwuCoJxvLYeRQcyPXfnOyRllFWvE9BWnKaoF3A5s3S" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(8166), "Carton", new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(8437) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9027), "Carton", new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9028) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9033), "Carton", new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9034) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9037), "Carton", new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9038) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9041), "Carton", new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9041) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UnitType", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9044), "Carton", new DateTime(2025, 11, 2, 5, 14, 44, 536, DateTimeKind.Utc).AddTicks(9045) });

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
    }
}
