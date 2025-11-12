using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FrozenApi.Data;
using FrozenApi.Models;
using System.Security.Claims;

namespace FrozenApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboardData()
    {
        // Get user role from token
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Staff";
        var isAdmin = role == "Admin";

        // Get today's date range (start of day to end of day)
        var today = DateTime.Today;
        var startOfDay = new DateTime(today.Year, today.Month, today.Day, 0, 0, 0);
        var endOfDay = startOfDay.AddDays(1).AddTicks(-1);

        // Calculate totals (excluding deleted sales)
        var totalSales = await _context.Sales
            .Where(s => !s.IsDeleted && s.InvoiceDate >= startOfDay && s.InvoiceDate <= endOfDay)
            .SumAsync(s => (decimal?)s.GrandTotal) ?? 0;

        var totalPurchases = await _context.Purchases
            .Where(p => p.PurchaseDate >= startOfDay && p.PurchaseDate <= endOfDay)
            .SumAsync(p => p.TotalAmount);

        var totalExpenses = await _context.Expenses
            .Where(e => e.Date >= startOfDay && e.Date <= endOfDay)
            .SumAsync(e => e.Amount);

        // Calculate profit (only for Admin)
        decimal? profitToday = null;
        if (isAdmin)
        {
            // Profit = Sales - COGS (Cost of Goods Sold) - Expenses
            // Calculate the actual cost of goods sold for today's sales
            var salesItems = await _context.SaleItems
                .Include(si => si.Product)
                .Include(si => si.Sale)
                .Where(si => si.Sale.InvoiceDate >= startOfDay && 
                            si.Sale.InvoiceDate <= endOfDay && 
                            !si.Sale.IsDeleted)
                .ToListAsync();

            var costOfGoodsSold = salesItems.Sum(si => si.Qty * si.Product.CostPrice);
            var grossProfit = totalSales - costOfGoodsSold;
            profitToday = grossProfit - totalExpenses;
        }

        // Pending Bills Count (sales where PaymentStatus is Pending or Partial, excluding deleted)
        var pendingBillsCount = await _context.Sales
            .Where(s => !s.IsDeleted && (s.PaymentStatus == SalePaymentStatus.Pending || s.PaymentStatus == SalePaymentStatus.Partial))
            .CountAsync();
        
        // Pending Payments Amount (sales where PaymentStatus is Pending or Partial, excluding deleted)
        // Use Sale.PaidAmount directly (maintained atomically by PaymentService)
        var pendingPayments = await _context.Sales
            .Where(s => !s.IsDeleted && (s.PaymentStatus == SalePaymentStatus.Pending || s.PaymentStatus == SalePaymentStatus.Partial))
            .SumAsync(s => (decimal?)(s.GrandTotal - s.PaidAmount)) ?? 0;

        // Low Stock Alerts (products with stock less than 100)
        var lowStockProducts = await _context.Products
            .Where(p => p.StockQty < 100)
            .Select(p => new LowStockProduct
            {
                Id = p.Id,
                Name = p.NameEn,
                StockQty = p.StockQty,
                UnitType = p.UnitType
            })
            .ToListAsync();

        var response = new DashboardResponse
        {
            TotalSales = totalSales,
            TotalPurchases = totalPurchases,
            TotalExpenses = totalExpenses,
            ProfitToday = profitToday, // null for Staff
            PendingPayments = pendingPayments,
            PendingBillsCount = pendingBillsCount,
            LowStockAlerts = lowStockProducts,
            IsAdmin = isAdmin
        };

        return Ok(response);
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetDetailedStatistics()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Staff";
        var isAdmin = role == "Admin";

        var today = DateTime.Today;
        var startOfDay = new DateTime(today.Year, today.Month, today.Day, 0, 0, 0);
        var endOfDay = startOfDay.AddDays(1).AddTicks(-1);

        // Get sales data (excluding deleted)
        var salesCount = await _context.Sales
            .Where(s => !s.IsDeleted && s.InvoiceDate >= startOfDay && s.InvoiceDate <= endOfDay)
            .CountAsync();

        var purchasesCount = await _context.Purchases
            .Where(p => p.PurchaseDate >= startOfDay && p.PurchaseDate <= endOfDay)
            .CountAsync();

        var expensesCount = await _context.Expenses
            .Where(e => e.Date >= startOfDay && e.Date <= endOfDay)
            .CountAsync();

        var pendingInvoicesCount = await _context.Sales
            .Where(s => !s.IsDeleted && (s.PaymentStatus == SalePaymentStatus.Pending || s.PaymentStatus == SalePaymentStatus.Partial))
            .CountAsync();

        var lowStockCount = await _context.Products
            .Where(p => p.StockQty < 100)
            .CountAsync();

        var response = new DashboardStatisticsResponse
        {
            SalesCount = salesCount,
            PurchasesCount = purchasesCount,
            ExpensesCount = expensesCount,
            PendingInvoicesCount = pendingInvoicesCount,
            LowStockCount = lowStockCount
        };

        return Ok(response);
    }
}

// DTOs
public class DashboardResponse
{
    public decimal TotalSales { get; set; }
    public decimal TotalPurchases { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal? ProfitToday { get; set; } // null for Staff role
    public decimal PendingPayments { get; set; }
    public int PendingBillsCount { get; set; }
    public List<LowStockProduct> LowStockAlerts { get; set; } = new();
    public bool IsAdmin { get; set; }
}

public class LowStockProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal StockQty { get; set; }
    public string UnitType { get; set; } = string.Empty;
}

public class DashboardStatisticsResponse
{
    public int SalesCount { get; set; }
    public int PurchasesCount { get; set; }
    public int ExpensesCount { get; set; }
    public int PendingInvoicesCount { get; set; }
    public int LowStockCount { get; set; }
}
