using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    /// <inheritdoc />
    public partial class AddConcurrencyAndIdempotency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add RowVersion column to Payments table (for optimistic concurrency)
            migrationBuilder.Sql(@"
                -- Add RowVersion column to Payments table
                ALTER TABLE Payments ADD COLUMN RowVersion BLOB;
            ");

            // Add RowVersion column to Customers table
            migrationBuilder.Sql(@"
                -- Add RowVersion column to Customers table
                ALTER TABLE Customers ADD COLUMN RowVersion BLOB;
            ");

            // Create PaymentIdempotencies table
            migrationBuilder.CreateTable(
                name: "PaymentIdempotencies",
                columns: table => new
                {
                    IdempotencyKey = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PaymentId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ResponseSnapshot = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentIdempotencies", x => x.IdempotencyKey);
                    table.ForeignKey(
                        name: "FK_PaymentIdempotencies_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PaymentIdempotencies_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Create unique index on IdempotencyKey
            migrationBuilder.CreateIndex(
                name: "IX_PaymentIdempotencies_IdempotencyKey",
                table: "PaymentIdempotencies",
                column: "IdempotencyKey",
                unique: true);

            // Create index on PaymentId for faster lookups
            migrationBuilder.CreateIndex(
                name: "IX_PaymentIdempotencies_PaymentId",
                table: "PaymentIdempotencies",
                column: "PaymentId");

            // Initialize RowVersion columns with empty BLOB
            migrationBuilder.Sql(@"
                UPDATE Payments SET RowVersion = x'' WHERE RowVersion IS NULL;
                UPDATE Customers SET RowVersion = x'' WHERE RowVersion IS NULL;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop indexes
            migrationBuilder.DropIndex(
                name: "IX_PaymentIdempotencies_PaymentId",
                table: "PaymentIdempotencies");

            migrationBuilder.DropIndex(
                name: "IX_PaymentIdempotencies_IdempotencyKey",
                table: "PaymentIdempotencies");

            // Drop PaymentIdempotencies table
            migrationBuilder.DropTable(
                name: "PaymentIdempotencies");

            // Note: SQLite doesn't support DROP COLUMN, so we'll leave RowVersion columns
            // They won't cause issues, just won't be used if we rollback
        }
    }
}

