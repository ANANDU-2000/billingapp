using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddExternalReferenceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add ExternalReference to Purchases if it doesn't exist
            migrationBuilder.AddColumn<string>(
                name: "ExternalReference",
                table: "Purchases",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            // Create unique index on Sales.ExternalReference (where not null)
            migrationBuilder.CreateIndex(
                name: "IX_Sales_ExternalReference",
                table: "Sales",
                column: "ExternalReference",
                unique: true,
                filter: "ExternalReference IS NOT NULL");

            // Create unique index on Purchases.ExternalReference (where not null)
            migrationBuilder.CreateIndex(
                name: "IX_Purchases_ExternalReference",
                table: "Purchases",
                column: "ExternalReference",
                unique: true,
                filter: "ExternalReference IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sales_ExternalReference",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Purchases_ExternalReference",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "ExternalReference",
                table: "Purchases");
        }
    }
}
