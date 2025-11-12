/*
Purpose: Add real-time balance tracking fields to Customer table
Author: AI Assistant
Date: 2025-11-11
*/
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FrozenApi.Migrations
{
    public partial class AddCustomerBalanceTracking : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add new balance tracking columns
            migrationBuilder.AddColumn<decimal>(
                name: "TotalSales",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalPayments",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PendingBalance",
                table: "Customers",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastPaymentDate",
                table: "Customers",
                type: "TEXT",
                nullable: true);

            // Backfill existing data - calculate totals from existing sales and payments
            migrationBuilder.Sql(@"
                -- Update TotalSales for each customer
                UPDATE Customers 
                SET TotalSales = COALESCE((
                    SELECT SUM(GrandTotal) 
                    FROM Sales 
                    WHERE Sales.CustomerId = Customers.Id 
                      AND Sales.IsDeleted = 0
                ), 0);

                -- Update TotalPayments for each customer
                UPDATE Customers 
                SET TotalPayments = COALESCE((
                    SELECT SUM(Amount) 
                    FROM Payments 
                    WHERE Payments.CustomerId = Customers.Id 
                      AND Payments.Status = 'CLEARED'
                ), 0);

                -- Update PendingBalance = TotalSales - TotalPayments
                UPDATE Customers 
                SET PendingBalance = TotalSales - TotalPayments;

                -- Update LastPaymentDate
                UPDATE Customers 
                SET LastPaymentDate = (
                    SELECT MAX(PaymentDate) 
                    FROM Payments 
                    WHERE Payments.CustomerId = Customers.Id
                );
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalSales",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "TotalPayments",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "PendingBalance",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "LastPaymentDate",
                table: "Customers");
        }
    }
}
