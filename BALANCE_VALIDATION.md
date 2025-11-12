# Real-Time Balance Tracking & Validation System

## Overview
This document explains the comprehensive real-time balance tracking system that ensures 100% data accuracy across all customer transactions, invoices, payments, and reports.

---

## 1️⃣ DATABASE SCHEMA

### Customer Balance Fields
Every `Customer` record now includes:
- **TotalSales** (decimal): Sum of all non-deleted invoice GrandTotal amounts
- **TotalPayments** (decimal): Sum of all CLEARED payment amounts
- **PendingBalance** (decimal): Calculated as `TotalSales - TotalPayments`
- **LastPaymentDate** (datetime): Date of most recent payment
- **Balance** (decimal): Legacy field kept for backward compatibility (synced with PendingBalance)

### Formula
```
PendingBalance = TotalSales - TotalPayments
```

When `PendingBalance` > `CreditLimit`, further credit invoices are blocked.

---

## 2️⃣ REAL-TIME BALANCE UPDATES

### A. Invoice Creation
**When**: New sale invoice is created
**Actions**:
1. Add invoice `GrandTotal` to `Customer.TotalSales`
2. Deduct stock quantities (create `InventoryTransaction` records)
3. If payment included and CLEARED:
   - Add payment amount to `Customer.TotalPayments`
4. Recalculate `PendingBalance = TotalSales - TotalPayments`
5. Update all related reports

**Code Location**: `SaleService.CreateSaleAsync()` → calls `BalanceService.UpdateCustomerBalanceOnInvoiceCreatedAsync()`

### B. Invoice Deletion
**When**: Invoice is marked as deleted (`IsDeleted = true`)
**Actions**:
1. Subtract invoice total from `Customer.TotalSales`
2. Restore stock quantities for all items
3. Delete all related payments
4. Subtract deleted payments from `Customer.TotalPayments`
5. Recalculate `PendingBalance`
6. Mark invoice status as "Cancelled"
7. Create audit log: "Invoice Deleted – ID: {InvoiceNo} by {User}"
8. Create admin alert for tracking

**Code Location**: `SaleService.DeleteSaleAsync()` → calls `BalanceService.UpdateCustomerBalanceOnInvoiceDeletedAsync()`

### C. Invoice Edit
**When**: Existing invoice is modified
**Actions**:
1. Calculate difference between old and new GrandTotal
2. Adjust `Customer.TotalSales` by the difference
3. Update stock quantities (restore old, deduct new)
4. Recalculate `PendingBalance`
5. Create invoice version snapshot
6. Create audit log with edit reason

**Code Location**: `SaleService.UpdateSaleAsync()` → calls `BalanceService.UpdateCustomerBalanceOnInvoiceEditedAsync()`

### D. Payment Creation
**When**: New payment is added
**Actions**:
1. If payment status is CLEARED:
   - Add amount to `Customer.TotalPayments`
2. Recalculate `PendingBalance`
3. Update related invoice:
   - Add to `Sale.PaidAmount`
   - Update `PaymentStatus` (Pending → Partial → Paid)
4. Update `Customer.LastPaymentDate`
5. Create audit log
6. Create admin alert (for tracking)

**Code Location**: `PaymentService.CreatePaymentAsync()` → calls `BalanceService.UpdateCustomerBalanceOnPaymentCreatedAsync()`

### E. Payment Deletion
**When**: Payment is removed (Admin only)
**Actions**:
1. Subtract amount from `Customer.TotalPayments`
2. Recalculate `PendingBalance`
3. Update related invoice:
   - Subtract from `Sale.PaidAmount`
   - Revert `PaymentStatus` (Paid → Partial → Pending)
4. Create audit log: "Payment Deleted – Amount: {Amount} by {User}"
5. Create admin alert

**Code Location**: `PaymentService.DeletePaymentAsync()` → calls `BalanceService.UpdateCustomerBalanceOnPaymentDeletedAsync()`

---

## 3️⃣ DATA VALIDATION & INTEGRITY

### Automatic Validation
The `BalanceService` provides validation methods:

```csharp
// Validate single customer
var result = await balanceService.ValidateCustomerBalanceAsync(customerId);

// Detect all mismatches across all customers
var mismatches = await balanceService.DetectAllBalanceMismatchesAsync();
```

### Validation Process
1. Query all non-deleted invoices for customer: `SUM(GrandTotal)`
2. Query all CLEARED payments for customer: `SUM(Amount)`
3. Calculate actual balance: `Actual = TotalSales - TotalPayments`
4. Compare with stored `Customer.PendingBalance`
5. If difference > 0.01 (rounding tolerance) → **Mismatch Detected**

### Auto-Alert on Mismatch
When validation detects a mismatch:
- Alert created: **"Balance mismatch for customer {Name}"**
- Severity: Warning
- Metadata includes: StoredBalance, ActualBalance, Difference
- Admin can click to view and fix

---

## 4️⃣ ADMIN VALIDATION PANEL

### API Endpoints (Admin Only)

**1. Validate Specific Customer**
```
GET /api/validation/customer/{customerId}
```
Returns: `BalanceValidationResult` with stored vs. actual comparison

**2. Detect All Mismatches**
```
GET /api/validation/detect-mismatches
```
Returns: List of all customers with balance mismatches

**3. Fix Specific Customer**
```
POST /api/validation/fix-customer/{customerId}
```
Recalculates balance from scratch and updates database

**4. Fix All Mismatches**
```
POST /api/validation/fix-all
```
Recalculates balances for all customers with mismatches

**5. Force Recalculate**
```
POST /api/validation/recalculate/{customerId}
```
Forces a complete recalculation regardless of mismatch status

### Frontend Integration
```javascript
import { validationAPI } from '../services'

// Detect mismatches
const { data } = await validationAPI.detectMismatches()
console.log(`Found ${data.length} mismatches`)

// Fix all
await validationAPI.fixAll()
```

---

## 5️⃣ BUSINESS SAFETY RULES

### Transaction Scope
✅ ALL balance updates happen inside database transactions
✅ Rollback on any error prevents partial updates
✅ Optimistic concurrency prevents duplicate updates

### Money Calculations
✅ All amounts use `DECIMAL(18,2)` precision
✅ Rounding applied: `Math.Round(value, 2, MidpointRounding.AwayFromZero)`
✅ 0.01 tolerance for validation comparisons

### Credit Limit Enforcement
```csharp
bool canCreate = await balanceService.CanCustomerReceiveCreditAsync(customerId, invoiceAmount);
if (!canCreate) {
    throw new Exception("Credit limit exceeded");
}
```

When `PendingBalance + InvoiceAmount > CreditLimit` → **Blocked**

### Audit Trail
Every critical action logged in `AuditLog` table:
- Invoice Created/Edited/Deleted
- Payment Created/Deleted
- Balance Recalculated
- Includes: UserID, Timestamp, Details (JSON)

---

## 6️⃣ REPORTS & DATA INTEGRITY

### Always Fresh Data
Reports query database directly (NO caching):
```sql
-- Sales Report
SELECT * FROM Sales WHERE IsDeleted = 0

-- Outstanding Bills
SELECT * FROM Sales 
WHERE PaymentStatus != 'Paid' 
  AND IsDeleted = 0

-- Customer Balance
SELECT TotalSales, TotalPayments, PendingBalance 
FROM Customers WHERE Id = @CustomerId
```

### Deleted Invoice Tracking
- Deleted invoices kept in database with `IsDeleted = true`
- Invoice numbers preserved in all reports
- "Invoice Deleted" tag shown in ledger
- Admin can view full deletion history

### Background Validation Job
Optional scheduled task to validate all customers nightly:
```csharp
// In startup/scheduler
await balanceService.DetectAllBalanceMismatchesAsync();
// Auto-fix or alert admin
```

---

## 7️⃣ ALERTS & NOTIFICATIONS

### Alert Types for Balance System
- **BalanceMismatch**: Stored balance doesn't match calculated
- **InvoiceDeleted**: Admin/staff deleted an invoice
- **PaymentDeleted**: Admin deleted a payment
- **ValidationError**: Credit limit exceeded or invalid data
- **DatabaseError**: Transaction failed or data corruption

### Alert Deduplication
- Similar alerts within 5 minutes are suppressed
- Prevents flooding dashboard with same error
- Auto-resolved when issue fixed

### Dashboard Integration
Admin sees:
- 🔔 Notification bell with unread count
- ⚠️ Balance mismatch alerts (clickable)
- 💰 Pending payment alerts
- 📊 Low stock alerts
- 🔒 Backup status alerts

---

## 8️⃣ TEST CHECKLIST

### Test Scenarios
✅ **Create Invoice** → Check `Customer.TotalSales` increases
✅ **Add Payment** → Check `Customer.TotalPayments` increases, `PendingBalance` decreases
✅ **Delete Payment** → Check `Customer.TotalPayments` decreases, `PendingBalance` increases
✅ **Delete Invoice** → Stock restored, totals reduced, "Invoice Deleted" shown in ledger
✅ **Edit Invoice** → Difference applied to `TotalSales`, balance updated
✅ **Reports** → Reflect all changes immediately (no stale data)
✅ **Run Validation** → No mismatches detected
✅ **Credit Limit** → Exceeding limit blocks new invoices

### Verification Commands
```bash
# Run migration
cd backend/FrozenApi
dotnet ef migrations add AddCustomerBalanceTracking
dotnet ef database update

# Test API
curl http://localhost:5000/api/validation/detect-mismatches
curl -X POST http://localhost:5000/api/validation/fix-all
```

---

## 9️⃣ MIGRATION & BACKFILL

### Initial Data Migration
When migration runs, it automatically backfills existing customer data:
```sql
-- Calculate TotalSales
UPDATE Customers SET TotalSales = (
    SELECT COALESCE(SUM(GrandTotal), 0) 
    FROM Sales 
    WHERE CustomerId = Customers.Id AND IsDeleted = 0
);

-- Calculate TotalPayments
UPDATE Customers SET TotalPayments = (
    SELECT COALESCE(SUM(Amount), 0) 
    FROM Payments 
    WHERE CustomerId = Customers.Id AND Status = 'CLEARED'
);

-- Calculate PendingBalance
UPDATE Customers SET PendingBalance = TotalSales - TotalPayments;
```

---

## 🔟 CODE STRUCTURE

### Services
- **BalanceService**: Core balance calculation and validation logic
- **SaleService**: Invoice management, calls `BalanceService` after transactions
- **PaymentService**: Payment management, calls `BalanceService` after transactions
- **ValidationController**: Admin endpoints for validation and fixes
- **AlertService**: Creates alerts for balance mismatches and errors

### Key Files
```
backend/FrozenApi/
├── Models/
│   └── Customer.cs                     # Added TotalSales, TotalPayments, PendingBalance
├── Services/
│   ├── BalanceService.cs              # NEW: Core balance tracking logic
│   ├── SaleService.cs                 # Updated: Integrated balance updates
│   ├── PaymentService.cs              # Updated: Integrated balance updates
│   └── AlertService.cs                # Updated: Added new alert types
├── Controllers/
│   └── ValidationController.cs        # NEW: Admin validation endpoints
└── Migrations/
    └── 20251111120000_AddCustomerBalanceTracking.cs

frontend/frozen-ui/src/
├── services/
│   └── index.js                       # Added validationAPI
└── components/
    └── AlertNotifications.jsx         # NEW: Notification bell UI
```

---

## 📝 SUMMARY

This system provides:
✅ **Real-time accuracy**: Balances update instantly after every transaction
✅ **Complete audit trail**: Every action tracked with user, timestamp, details
✅ **Data integrity**: Validation detects and fixes mismatches automatically
✅ **Admin control**: Full visibility and fix-it tools for balance issues
✅ **Safety**: Credit limits enforced, transactions atomic, concurrency handled
✅ **Transparency**: Deleted invoices tracked, alerts for all critical events

**No more stale data. No more balance errors. Always accurate, always auditable.**

---

*Last Updated: November 11, 2025*
*System Version: 2.0 - Real-Time Balance Tracking*
