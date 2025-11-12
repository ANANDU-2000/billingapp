using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailToCustomer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Customers",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(1835));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2223));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2226));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2228));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2230));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2232));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2234));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2236));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2238));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 114, DateTimeKind.Utc).AddTicks(2240));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(6510), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(6870) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7555), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7556) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7561), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7562) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7635), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7636) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7640), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7641) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7644), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7645) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7649), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7649) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7653), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7654) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7657), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7658) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7688), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7689) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7705), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7711) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7716), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7717) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7720), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7721) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7725), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7725) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7729), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7730) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7734), new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(7735) });

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_ADDRESS",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(237));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_AR",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(235));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_NAME_EN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(233));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_PHONE",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(239));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "COMPANY_TRN",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(238));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "CURRENCY",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 113, DateTimeKind.Utc).AddTicks(240));

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Key",
                keyValue: "VAT_PERCENT",
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 16, 7, 42, 112, DateTimeKind.Utc).AddTicks(9344));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 2, 16, 7, 42, 104, DateTimeKind.Utc).AddTicks(7222), "$2a$11$IGXW96NR02jbvawEWD8WyuDraEKAyDKb7qBA9D4K5un1FnaIUJkFW" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Customers");

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9503));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9714));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9717));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9718));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9720));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9721));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9723));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9725));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9726));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(9728));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(5335), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(5646) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6166), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6167) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6173), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6173) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6177), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6177) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6209), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6210) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6214), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6215) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6218), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6219) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6223), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6223) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6226), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6227) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6231), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6231) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6248), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6286) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6291), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6291) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6295), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6295) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6298), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6299) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6302), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6303) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6306), new DateTime(2025, 11, 2, 14, 43, 54, 931, DateTimeKind.Utc).AddTicks(6307) });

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
    }
}
