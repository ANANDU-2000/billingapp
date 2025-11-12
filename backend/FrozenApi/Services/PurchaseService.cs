/*
Purpose: Purchase service for supplier purchase management
Author: AI Assistant
Date: 2024
*/
using Microsoft.EntityFrameworkCore;
using FrozenApi.Data;
using FrozenApi.Models;

namespace FrozenApi.Services
{
    public interface IPurchaseService
    {
        Task<PagedResponse<PurchaseDto>> GetPurchasesAsync(int page = 1, int pageSize = 10);
        Task<PurchaseDto?> GetPurchaseByIdAsync(int id);
        Task<PurchaseDto> CreatePurchaseAsync(CreatePurchaseRequest request, int userId);
    }

    public class PurchaseService : IPurchaseService
    {
        private readonly AppDbContext _context;

        public PurchaseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<PurchaseDto>> GetPurchasesAsync(int page = 1, int pageSize = 10)
        {
            var query = _context.Purchases
                .Include(p => p.Items)
                    .ThenInclude(i => i.Product)
                .AsQueryable();

            var totalCount = await query.CountAsync();
            var purchases = await query
                .OrderByDescending(p => p.PurchaseDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PurchaseDto
                {
                    Id = p.Id,
                    SupplierName = p.SupplierName,
                    InvoiceNo = p.InvoiceNo,
                    PurchaseDate = p.PurchaseDate,
                    TotalAmount = p.TotalAmount,
                    Items = p.Items.Select(i => new PurchaseItemDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.Product.NameEn,
                        UnitType = i.UnitType,
                        Qty = i.Qty,
                        UnitCost = i.UnitCost,
                        LineTotal = i.LineTotal
                    }).ToList()
                })
                .ToListAsync();

            return new PagedResponse<PurchaseDto>
            {
                Items = purchases,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };
        }

        public async Task<PurchaseDto?> GetPurchaseByIdAsync(int id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null) return null;

            return new PurchaseDto
            {
                Id = purchase.Id,
                SupplierName = purchase.SupplierName,
                InvoiceNo = purchase.InvoiceNo,
                PurchaseDate = purchase.PurchaseDate,
                TotalAmount = purchase.TotalAmount,
                Items = purchase.Items.Select(i => new PurchaseItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.NameEn,
                    UnitType = i.UnitType,
                    Qty = i.Qty,
                    UnitCost = i.UnitCost,
                    LineTotal = i.LineTotal
                }).ToList()
            };
        }

        public async Task<PurchaseDto> CreatePurchaseAsync(CreatePurchaseRequest request, int userId)
        {
            // Validate unique supplier + invoice number
            var existing = await _context.Purchases
                .FirstOrDefaultAsync(p => 
                    p.SupplierName.ToLower() == request.SupplierName.ToLower() && 
                    p.InvoiceNo == request.InvoiceNo);
            
            if (existing != null)
            {
                throw new InvalidOperationException(
                    $"Purchase invoice '{request.InvoiceNo}' from supplier '{request.SupplierName}' already exists.");
            }
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {

                decimal totalAmount = 0;
                var purchaseItems = new List<PurchaseItem>();
                var inventoryTransactions = new List<InventoryTransaction>();

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                        throw new InvalidOperationException($"Product with ID {item.ProductId} not found");

                    var lineTotal = item.Qty * item.UnitCost;
                    totalAmount += lineTotal;

                    var purchaseItem = new PurchaseItem
                    {
                        ProductId = item.ProductId,
                        UnitType = item.UnitType,
                        Qty = item.Qty,
                        UnitCost = item.UnitCost,
                        LineTotal = lineTotal
                    };

                    purchaseItems.Add(purchaseItem);

                    // Calculate base quantity and update stock
                    var baseQty = item.Qty * product.ConversionToBase;
                    product.StockQty += baseQty;
                    product.UpdatedAt = DateTime.UtcNow;
                    
                    // Update cost price if provided (use purchase cost as new cost price)
                    if (item.UnitCost > 0)
                    {
                        // Update cost price based on base unit
                        var costPerBaseUnit = item.UnitCost / product.ConversionToBase;
                        product.CostPrice = costPerBaseUnit;
                    }

                    // Create inventory transaction
                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = item.ProductId,
                        ChangeQty = baseQty,
                        TransactionType = TransactionType.Purchase,
                        RefId = null, // Will be updated after purchase is created
                        CreatedAt = DateTime.UtcNow
                    };

                    inventoryTransactions.Add(inventoryTransaction);
                }

                var purchase = new Purchase
                {
                    SupplierName = request.SupplierName,
                    InvoiceNo = request.InvoiceNo,
                    PurchaseDate = request.PurchaseDate,
                    TotalAmount = totalAmount,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Purchases.Add(purchase);
                await _context.SaveChangesAsync();

                // Update purchase items with purchase ID
                foreach (var item in purchaseItems)
                {
                    item.PurchaseId = purchase.Id;
                }

                _context.PurchaseItems.AddRange(purchaseItems);

                // Update inventory transactions with purchase ID
                foreach (var invTx in inventoryTransactions)
                {
                    invTx.RefId = purchase.Id;
                }

                _context.InventoryTransactions.AddRange(inventoryTransactions);

                // Create audit log
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Action = "Purchase Created",
                    Details = $"Supplier: {request.SupplierName}, Invoice: {request.InvoiceNo}, Total: {totalAmount:C}",
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetPurchaseByIdAsync(purchase.Id) ?? throw new InvalidOperationException("Failed to retrieve created purchase");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }

    public class PurchaseDto
    {
        public int Id { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<PurchaseItemDto> Items { get; set; } = new();
    }

    public class PurchaseItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string UnitType { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public decimal UnitCost { get; set; }
        public decimal LineTotal { get; set; }
    }
}

