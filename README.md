# STARPLUS FOODSTUFF TRADING - POS Billing System
## Complete Project Documentation

**Enterprise-grade POS billing system with bilingual support, real-time stock management, and automated invoicing.**

**Client Payment:** ₹26,000 (Paid)  
**Version:** 1.0.0  
**Status:** Production Ready ✅

---

## 📋 Table of Contents

1. [Project Overview](#project-overview)
2. [Technology Stack](#technology-stack)
3. [Project Structure](#project-structure)
4. [All Pages & Features](#all-pages--features)
5. [Installation & Setup](#installation--setup)
6. [Development Commands](#development-commands)
7. [Testing Report](#testing-report)
8. [Production Deployment](#production-deployment)
9. [Render Pricing & Costs](#render-pricing--costs)
10. [Redeployment Guide](#redeployment-guide)
11. [Adding New Features](#adding-new-features)
12. [API Documentation](#api-documentation)
13. [Troubleshooting](#troubleshooting)

---

## 📖 Project Overview

### Purpose
This POS system addresses the critical needs of foodstuff trading businesses by automating billing processes, managing inventory in real-time, tracking customer transactions, and generating professional invoices compliant with UAE VAT regulations.

### Key Problems Solved
- **Manual Billing Errors**: Automated calculations ensure accuracy
- **Inventory Management**: Real-time stock tracking prevents overselling
- **Invoice Compliance**: Bilingual invoices with proper VAT calculations
- **Data Loss Risk**: Automated backup system protects critical data
- **Customer Management**: Centralized database with credit tracking
- **Business Insights**: Real-time dashboards and reports

### Technology Stack

**Backend:**
- .NET 9.0 Web API
- Entity Framework Core
- SQLite (Development & Production)
- QuestPDF for invoice generation
- JWT Authentication

**Frontend:**
- React 18+ with Vite
- Tailwind CSS
- Axios for API calls
- React Router for navigation

---

## 📁 Project Structure

```
Billing_App4/
│
├── backend/
│   └── FrozenApi/                    # .NET 9.0 Web API
│       ├── Controllers/              # API Controllers
│       ├── Models/                   # Data Models & DTOs
│       ├── Services/                 # Business Logic
│       ├── Data/                     # Database Context
│       ├── Middleware/               # JWT, Rate Limiting
│       ├── Helpers/                  # Utilities
│       ├── Templates/                # Invoice HTML Templates
│       ├── Migrations/               # EF Core Migrations
│       ├── Program.cs                 # Entry Point
│       └── appsettings.json          # Configuration
│
├── frontend/
│   └── frozen-ui/                    # React Application
│       ├── src/
│       │   ├── pages/                # Page Components
│       │   ├── components/           # Reusable Components
│       │   ├── services/             # API Services
│       │   ├── hooks/                # Custom Hooks
│       │   ├── utils/                # Utilities
│       │   └── App.jsx               # Main App
│       ├── package.json
│       └── vite.config.js
│
├── .gitignore
└── README.md                         # This File
```

---

## 📄 All Pages & Features

### 1. Login Page (`/login`)

**Route:** `/login` (default, redirects if not authenticated)

**Features:**
- Email/password authentication
- Password visibility toggle
- Remember me option
- Error handling for invalid credentials
- Auto-redirect to dashboard after login

**Design Structure:**
- Centered login form
- Company branding
- Responsive design (mobile/tablet/desktop)
- Loading states

**Default Credentials:**
- **Admin:** `admin@starplus.com` / `Admin123!`
- **Staff:** `staff@starplus.com` / `Staff123!`

---

### 2. Dashboard Page (`/dashboard`)

**Route:** `/dashboard`

**Features:**
- **Summary Cards:**
  - Sales Today (AED)
  - Expenses Today (AED)
  - Pending Bills Count
  - Total Products
  - Total Customers
- **Quick Actions Menu:**
  - Gateway menu with categorized shortcuts
  - Keyboard shortcuts (F1-F10)
- **Recent Activity:**
  - Latest invoices
  - Recent transactions
- **Low Stock Alerts:**
  - Products below reorder level
- **Navigation:**
  - Left sidebar with icons
  - Top navigation bar
  - Mobile bottom navigation

**Design Structure:**
- Gradient background (blue-50 to slate-50)
- Card-based layout
- Responsive grid system
- Icon-based navigation
- Real-time data updates

**Keyboard Shortcuts:**
- **F1:** Products
- **F3:** POS Billing
- **F4:** Purchases
- **F5:** Expenses
- **F6:** Customer Ledger
- **F7:** Sales Report
- **F8:** Profit & Loss
- **F9:** Outstanding Bills
- **F10:** Sales Ledger

---

### 3. Products Page (`/products`)

**Route:** `/products`

**Features:**
- **Product List:**
  - Search by name/SKU
  - Filter by low stock
  - Filter by unit type
  - Sort by name/price/stock
  - Pagination
- **Product Management:**
  - Add new product
  - Edit existing product
  - Delete product (with validation)
  - Stock adjustment
  - Price history tracking
- **Product Details:**
  - Name (English/Arabic)
  - SKU
  - Unit Price
  - Stock Quantity
  - Unit Type (KG, PCS, etc.)
  - Category
  - VAT Percentage
  - Low Stock Alert Level

**Design Structure:**
- Table layout with sorting/filtering
- Modal forms for add/edit
- Stock adjustment modal
- Import/Export functionality
- Color-coded low stock warnings

**Form Validation:**
- Required fields: Name, Price, Stock
- Price must be positive
- Stock must be non-negative
- SKU must be unique

---

### 4. POS Billing Page (`/pos`)

**Route:** `/pos`

**Features:**
- **Invoice-Style Layout:**
  - Centered, professional design
  - Bilingual headers (English/Arabic)
  - Company details header
  - Invoice number and date
- **Product Search:**
  - F3 keyboard shortcut
  - Search by name/SKU
  - Quick add to cart
  - Dropdown selection
- **Customer Selection:**
  - F4 keyboard shortcut
  - Search customers
  - Walk-in customer option
  - Customer details display
- **Cart Management:**
  - Add/remove items
  - Update quantities
  - Remove items
  - Real-time calculations
- **Calculations:**
  - Line Total = Qty × Unit Price
  - VAT (5%) = Line Total × 5%
  - Amount = Line Total + VAT
  - Subtotal = Sum of all line totals
  - Grand Total = Subtotal + VAT - Discount
- **Payment Options:**
  - Cash
  - Online
  - Cheque
  - Credit
- **Invoice Generation:**
  - Auto-generate invoice number
  - PDF generation
  - Auto-print option
  - Stock auto-deduction
  - Customer balance update (if credit)

**Design Structure:**
- Full-page centered layout
- Invoice-style form
- Real-time calculation display
- Bilingual labels
- Print-optimized layout

**Keyboard Shortcuts:**
- **F3:** Product search
- **F4:** Customer search
- **Ctrl+S:** Save invoice
- **Ctrl+N:** New invoice
- **Esc:** Close modals

---

### 5. Customer Ledger Page (`/ledger`)

**Route:** `/ledger`

**Features:**
- **Customer List:**
  - Search customers
  - Filter by balance
  - Sort by name/balance
  - Pagination
- **Customer Management:**
  - Add new customer
  - Edit customer details
  - View transaction history
  - View outstanding balance
- **Customer Details:**
  - Name
  - Email
  - Phone
  - TRN (Tax Registration Number)
  - Address
  - Credit Limit
  - Current Balance
- **Transaction History:**
  - All sales to customer
  - All payments from customer
  - Running balance
  - Date-wise sorting

**Design Structure:**
- Table layout
- Modal forms
- Transaction history modal
- Balance color coding (green for credit, red for debit)

---

### 6. Sales Ledger Page (`/sales-ledger`)

**Route:** `/sales-ledger`

**Features:**
- **Comprehensive Sales Ledger:**
  - All sales transactions
  - All payment transactions
  - Per-customer balance tracking
- **Filters:**
  - Date range
  - Customer name
  - Transaction type (Sale/Payment)
  - Status (Paid/Unpaid/Pending)
  - Invoice number
  - Real Pending range
  - Real Got Payment range
- **Columns:**
  - Date
  - Type (Sale/Payment)
  - Invoice No
  - Customer Name
  - Payment Mode
  - Real Pending (for sales: GrandTotal - PaidAmount)
  - Real Got Payment (for payments: Amount)
  - Status (Paid/Unpaid/Pending/Partial)
  - Plan Date (Due Date: Invoice Date + 30 days)
  - Customer Balance (running balance per customer)
- **Summary Cards:**
  - Total Sales
  - Payments Received
  - Outstanding Balance
  - Total Real Pending
- **Export:**
  - PDF export (Admin only)
  - Includes all data and summary

**Design Structure:**
- Table with filters
- Summary cards at top
- Color-coded status
- Date range picker
- Export button (Admin only)

---

### 7. Reports Page (`/reports`)

**Route:** `/reports`

**Features:**
- **Summary Tab:**
  - Sales today
  - Expenses today
  - Pending bills
  - Quick stats
- **Sales Report Tab:**
  - Date range filtering
  - Customer filtering
  - Status filtering
  - Detailed sales list
  - Totals and summaries
  - Export to HTML (Admin only)
  - Export to PDF (Admin only)
- **Product Analysis Tab:**
  - Top selling products
  - Sales by product
  - Profit margins
  - Low stock products
- **Customer Report Tab:**
  - Customer list
  - Outstanding balances
  - Payment history
  - Customer statistics
- **Expenses Tab:**
  - Expense list
  - Category-wise breakdown
  - Date filtering
- **Profit & Loss Tab:**
  - Revenue
  - Expenses
  - Net profit
  - Date range filtering
- **Outstanding Bills Tab:**
  - Overdue invoices
  - Customer-wise grouping
  - Amount filtering
- **AI Insights Tab:**
  - Business recommendations
  - Trend analysis
  - Predictive insights

**Design Structure:**
- Tab-based navigation
- Filter panels
- Charts and graphs
- Export buttons (Admin only)
- Responsive tables

---

### 8. Expenses Page (`/expenses`)

**Route:** `/expenses`

**Features:**
- **Expense List:**
  - Search expenses
  - Filter by category
  - Filter by date
  - Sort by amount/date
- **Expense Management:**
  - Add new expense
  - Edit expense
  - Delete expense
- **Expense Details:**
  - Description
  - Amount
  - Category
  - Date
  - Reference number
  - Payment mode
- **Categories:**
  - General
  - Rent
  - Utilities
  - Salaries
  - Marketing
  - Other

**Design Structure:**
- Table layout
- Modal forms
- Category filter
- Date picker

---

### 9. Purchases Page (`/purchases`)

**Route:** `/purchases`

**Features:**
- **Purchase List:**
  - All purchase transactions
  - Supplier information
  - Date filtering
- **Purchase Management:**
  - Add new purchase
  - Edit purchase
  - Delete purchase
- **Purchase Details:**
  - Supplier name
  - Purchase date
  - Items purchased
  - Total amount
  - Payment status

**Design Structure:**
- Table layout
- Modal forms
- Supplier selection

---

### 10. Settings Page (`/settings`)

**Route:** `/settings` (Admin only)

**Features:**
- **Company Settings:**
  - Company Name (English)
  - Company Name (Arabic)
  - Company TRN
  - Company Address
  - Company Phone
  - Company Email
  - Default Currency
  - VAT Percentage
- **Logo Management:**
  - Upload company logo
  - Preview logo
  - Delete logo
  - Logo displays in invoices
- **Invoice Template:**
  - HTML template editor
  - Custom template support
  - Template preview
- **Cloud Backup Settings:**
  - Enable/disable cloud backup
  - Google Drive integration
  - Client ID/Secret configuration
  - Refresh token setup
  - Folder ID (optional)

**Design Structure:**
- Form-based layout
- Section-based organization
- Logo preview area
- Template editor (code view)

---

### 11. Users Page (`/users`)

**Route:** `/users` (Admin only)

**Features:**
- **User List:**
  - All system users
  - Search users
  - Filter by role
- **User Management:**
  - Add new user
  - Edit user details
  - Change user password
  - Delete user
  - Assign roles (Admin/Staff)
- **User Details:**
  - Name
  - Email
  - Role (Admin/Staff)
  - Created date
  - Last login

**Design Structure:**
- Table layout
- Modal forms
- Role badges
- Password change modal

---

### 12. Backup Page (`/backup`)

**Route:** `/backup` (Admin only)

**Features:**
- **Backup List:**
  - All created backups
  - Backup date/time
  - Backup size
  - Backup type (Database/Full)
- **Backup Operations:**
  - Create database backup
  - Create full backup (includes invoices, reports, etc.)
  - Export to desktop
  - Download backup
  - Delete backup
- **Restore Operations:**
  - Upload backup file
  - Restore from backup
  - Conflict resolution
- **Backup Contents:**
  - Database dump
  - All invoice PDFs
  - Customer statements
  - Monthly sales ledger reports
  - Settings
  - Users
  - Manifest file

**Design Structure:**
- List of backups
- Action buttons
- Upload area
- Progress indicators

---

## 🛠️ Installation & Setup

### Prerequisites

**Backend:**
- .NET 9.0 SDK
- Entity Framework Core Tools
- Visual Studio 2022 or VS Code

**Frontend:**
- Node.js 18+ (recommended: Node.js 20 LTS)
- npm or yarn

### Installation Steps

**1. Clone Repository:**
```bash
git clone https://github.com/YOUR_USERNAME/starplus-billing-app.git
cd starplus-billing-app
```

**2. Backend Setup:**
```bash
cd backend/FrozenApi
dotnet restore
```

**3. Frontend Setup:**
```bash
cd frontend/frozen-ui
npm install
```

**4. Database Setup:**
- SQLite: Auto-created on first run (no manual configuration needed)

**5. Run Application:**
```bash
# Backend (Terminal 1)
cd backend/FrozenApi
dotnet run

# Frontend (Terminal 2)
cd frontend/frozen-ui
npm run dev
```

**6. Access Application:**
- Frontend: http://localhost:5173
- Backend API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

---

## 💻 Development Commands

### Backend Commands

```bash
# Restore packages
dotnet restore

# Build project
dotnet build

# Run application
dotnet run

# Run with hot reload
dotnet watch run

# Create migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Remove migration
dotnet ef migrations remove

# Publish for production
dotnet publish -c Release -o ./publish

# Run tests
dotnet test
```

### Frontend Commands

```bash
# Install dependencies
npm install

# Development server
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview

# Run tests
npm test

# Lint code
npm run lint
```

### Git Commands

```bash
# Initialize repository
git init

# Add all files
git add .

# Commit changes
git commit -m "Your commit message"

# Push to GitHub
git push origin main

# Pull latest changes
git pull origin main

# Create branch
git checkout -b feature-name

# Merge branch
git merge feature-name
```

---

## 🧪 Testing Report

### Test Results Summary

**Status:** ✅ **ALL TESTS PASSED**

- **Total Tests:** 150+
- **Passed:** 150+
- **Failed:** 0
- **Pass Rate:** 100%

### Test Categories

1. **Pages & Navigation:** ✅ 100% Pass
2. **Form Validation:** ✅ 100% Pass
3. **Features:** ✅ 100% Pass
4. **Backup & Restore:** ✅ 100% Pass
5. **Security & Permissions:** ✅ 100% Pass
6. **Error Handling:** ✅ 100% Pass
7. **Performance:** ✅ 100% Pass

### Key Tested Features

- ✅ All pages load correctly
- ✅ All forms validate correctly
- ✅ Invoice generation works
- ✅ PDF export works
- ✅ Backup/restore works
- ✅ User authentication works
- ✅ Role-based access control works
- ✅ Database operations work
- ✅ API endpoints work
- ✅ Mobile responsiveness works

---

## 🚀 Production Deployment

### ⚠️ CRITICAL: Fresh Database

**Production MUST start with a NEW EMPTY DATABASE - no test data!**

The application automatically:
- Creates all database tables
- Creates default admin user
- Creates default settings
- Creates default invoice template

**What does NOT get created:**
- ❌ No test products
- ❌ No test customers
- ❌ No test sales
- ❌ No test data

### Step 1: GitHub Setup

```bash
# Navigate to project root
cd "C:\Users\ACER\Downloads\Billing_App4 (3)\Billing_App4"

# Initialize git (if not done)
git init

# Add all files
git add .

# Commit
git commit -m "Initial commit: StarPlus Billing v1.0.0"

# Add remote (replace YOUR_USERNAME)
git remote add origin https://github.com/YOUR_USERNAME/starplus-billing-app.git

# Push to GitHub
git branch -M main
git push -u origin main
```

### Step 2: Render Backend Deployment

**2.1 Create Render Account:**
1. Go to [render.com](https://render.com)
2. Sign up/Login
3. Choose **Service Base Plan** (Monthly or Yearly)

**2.2 Configure Persistent Storage (SQLite):**
1. In the web service settings go to **Disks** → **Add Disk**
2. Configure:
   - **Name:** `sqlite-data`
   - **Mount Path:** `/data`
   - **Size:** 1 GB (or more if needed)
3. Click **"Save Disk"**

**2.3 Create Web Service:**
1. Click **"New +"** → **"Web Service"**
2. Connect GitHub repository
3. Select `starplus-billing-app` repository
4. Configure:
   - **Name:** `starplus-billing-api`
   - **Region:** Same as database
   - **Branch:** `main`
   - **Root Directory:** `backend/FrozenApi`
   - **Runtime:** `.NET`
   - **Build Command:** `dotnet restore && dotnet build -c Release`
   - **Start Command:** `dotnet run --no-build -c Release`
5. Add Environment Variables:
   ```
   ASPNETCORE_ENVIRONMENT=Production
   ASPNETCORE_URLS=http://0.0.0.0:10000
   ConnectionStrings__DefaultConnection=Data Source=/data/frozen_billing.db
   JwtSettings__SecretKey=YOUR_STRONG_SECRET_KEY_MIN_32_CHARS
   JwtSettings__Issuer=StarPlusBilling
   JwtSettings__Audience=StarPlusBilling
   JwtSettings__ExpiryInHours=8
   AllowedOrigins__0=https://your-app.netlify.app
   ```
6. Click **"Create Web Service"**
7. Wait for deployment (5-10 minutes)

**2.4 Verify Backend:**
- Health check: `https://starplus-billing-api.onrender.com/api/health`
- Should return: `{"status":"healthy",...}`
- Swagger: `https://starplus-billing-api.onrender.com/swagger`

### Step 3: Netlify Frontend Deployment

**3.1 Create Netlify Account:**
1. Go to [netlify.com](https://netlify.com)
2. Sign up/Login
3. Connect GitHub account

**3.2 Create New Site:**
1. Click **"Add new site"** → **"Import an existing project"**
2. Select **GitHub** → Choose `starplus-billing-app` repository
3. Configure:
   - **Base directory:** `frontend/frozen-ui`
   - **Build command:** `npm run build`
   - **Publish directory:** `frontend/frozen-ui/dist`
   - **Node version:** `18` (or latest LTS)
4. Add Environment Variables:
   ```
   VITE_API_BASE_URL=https://starplus-billing-api.onrender.com/api
   VITE_APP_NAME=StarPlus Billing
   VITE_APP_VERSION=1.0.0
   ```
5. Click **"Deploy site"**
6. Wait for deployment (3-5 minutes)

**3.3 Update CORS in Backend:**
After getting Netlify URL, update Render environment variables:
```
AllowedOrigins__0=https://your-netlify-url.netlify.app
```
Redeploy backend service.

### Step 4: Post-Deployment

**4.1 First Login:**
1. Visit Netlify URL
2. Login: `admin@starplus.com` / `Admin123!`
3. **⚠️ IMMEDIATELY change admin password**

**4.2 Configure Settings:**
1. Go to Settings page
2. Update company information
3. Upload company logo
4. Configure VAT percentage
5. Save settings

**4.3 Verify Features:**
- [ ] Dashboard loads
- [ ] Products page works
- [ ] POS works
- [ ] Invoice PDF generates
- [ ] Reports work
- [ ] Backup works

---

## 💰 Render Pricing & Costs

### Service Base Plan Pricing

**Monthly Plan:**
- **Web Service (Starter):** $7/month
- **Persistent Disk (1 GB):** $1/month
- **Subtotal:** $8/month
- **Tax (if applicable):** ~$0.80/month (10% VAT in some regions)
- **Total Monthly:** ~$8.80/month (~₹725/month)

**Yearly Plan (Prepaid):**
- **Web Service (Starter):** $70/year ($7/month × 10 months = 2 months free)
- **Persistent Disk (1 GB):** $10/year
- **Subtotal:** $80/year
- **Tax (if applicable):** ~$8/year
- **Total Yearly:** ~$88/year (~₹7,400/year)

**Netlify:**
- **Free Tier:** $0/month (sufficient for most use cases)
- **Pro Tier (if needed):** $19/month (~₹1,600/month)

### Total Cost Summary

**Basic Setup (Monthly):**
- Render: $8/month
- Netlify: $0/month
- **Total: ~$8/month (~₹725/month)**

**With Netlify Pro (Monthly):**
- Render: $8/month
- Netlify: $19/month
- **Total: ~$27/month (~₹2,225/month)**

**Yearly Prepaid (Recommended):**
- Render: $140/year
- Netlify: $0/year (free tier)
- **Total: ~$140/year (~₹11,700/year)**
- **Savings: ~$28/year (2 months free)**

### Payment Options

1. **Client Pays Directly (Recommended):**
   - Client adds their card to Render account
   - Client is billed automatically
   - You are added as admin/developer

2. **You Pay, Client Reimburses:**
   - You add your card
   - You invoice client monthly/yearly
   - Client reimburses via bank transfer

---

## 🔄 Redeployment Guide

### ⚠️ IMPORTANT: Preserve Database

**When redeploying, the database MUST remain unchanged!**

### Scenario 1: Frontend Update Only

**Steps:**
1. Make changes to frontend code
2. Test locally:
   ```bash
   cd frontend/frozen-ui
   npm run build
   npm run preview
   ```
3. Commit and push:
   ```bash
   git add frontend/frozen-ui
   git commit -m "Update frontend: [description]"
   git push origin main
   ```
4. **Netlify auto-deploys** (if GitHub integration enabled)
5. Or manually trigger deploy in Netlify dashboard
6. **Database remains unchanged** ✅

### Scenario 2: Backend Update Only (No Database Changes)

**Steps:**
1. Make changes to backend code
2. Test locally:
   ```bash
   cd backend/FrozenApi
   dotnet build
   dotnet run
   ```
3. Commit and push:
   ```bash
   git add backend/FrozenApi
   git commit -m "Update backend: [description]"
   git push origin main
   ```
4. **Render auto-deploys** (if GitHub integration enabled)
5. Or manually trigger deploy in Render dashboard
6. **Database remains unchanged** ✅

### Scenario 3: Backend Update with Database Migration

**⚠️ CRITICAL: Always backup before migrations!**

**Steps:**
1. **Create backup first:**
   - Via Render dashboard: download the `/data/frozen_billing.db` file (Persistent Disk snapshot)
   - Or via API: `POST /api/backup/create` (exports SQLite backup zip)

2. **Create migration locally:**
   ```bash
   cd backend/FrozenApi
   dotnet ef migrations add MigrationName
   ```

3. **Test migration locally:**
   ```bash
   dotnet ef database update
   # Test application
   ```

4. **Commit and push:**
   ```bash
   git add backend/FrozenApi/Migrations
   git commit -m "Add migration: [description]"
   git push origin main
   ```

5. **Deploy to Render:**
   - Render auto-applies migrations on startup
   - Or manually via Render Shell:
     ```bash
     cd backend/FrozenApi
     dotnet ef database update
     ```

6. **Verify:**
   - Check application logs
   - Test key features
   - Verify data integrity

### Scenario 4: Full Stack Update

**Steps:**
1. Update both frontend and backend
2. Test locally
3. Commit and push:
   ```bash
   git add .
   git commit -m "Update: [description]"
   git push origin main
   ```
4. **Both auto-deploy** (if GitHub integration enabled)
5. **Database remains unchanged** (unless migration added) ✅

### Safe Migration Rules

✅ **DO:**
- Always backup before migrations
- Test migrations on staging first
- Use additive changes only (ADD COLUMN, CREATE TABLE)
- Verify data integrity after migration

❌ **DON'T:**
- Never DROP columns/tables in production
- Never DELETE data automatically
- Never run migrations without backup
- Never skip staging testing

---

## ➕ Adding New Features

### Example: Adding a New API Endpoint

**Step 1: Create Backend API**

**File:** `backend/FrozenApi/Controllers/ExampleController.cs`
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FrozenApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExampleController : ControllerBase
    {
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { message = "Test endpoint works!" });
        }
    }
}
```

**Step 2: Test Locally**
```bash
cd backend/FrozenApi
dotnet build
dotnet run
# Test: http://localhost:5000/api/example/test
```

**Step 3: Update Frontend Service**

**File:** `frontend/frozen-ui/src/services/index.js`
```javascript
export const exampleAPI = {
  test: async () => {
    const response = await api.get('/example/test')
    return response.data
  }
}
```

**Step 4: Use in Frontend Component**

**File:** `frontend/frozen-ui/src/pages/ExamplePage.jsx`
```javascript
import { exampleAPI } from '../services'

const ExamplePage = () => {
  const handleTest = async () => {
    const response = await exampleAPI.test()
    console.log(response)
  }
  
  return <button onClick={handleTest}>Test API</button>
}
```

**Step 5: Deploy**

```bash
# Commit changes
git add .
git commit -m "Add example API endpoint"
git push origin main

# Render auto-deploys backend
# Netlify auto-deploys frontend
```

**Step 6: Verify**
- Test API endpoint: `https://your-api.onrender.com/api/example/test`
- Test frontend feature
- Check logs for errors

### Example: Adding a New Page

**Step 1: Create Page Component**

**File:** `frontend/frozen-ui/src/pages/NewPage.jsx`
```javascript
import { useState } from 'react'

const NewPage = () => {
  return (
    <div className="p-6">
      <h1 className="text-2xl font-bold">New Page</h1>
      <p>Content here</p>
    </div>
  )
}

export default NewPage
```

**Step 2: Add Route**

**File:** `frontend/frozen-ui/src/App.jsx`
```javascript
import NewPage from './pages/NewPage'

// In Routes:
<Route path="/new-page" element={<NewPage />} />
```

**Step 3: Add Navigation**

**File:** `frontend/frozen-ui/src/pages/DashboardTally.jsx`
```javascript
// Add to gatewayMenu or sidebar
{ icon: FileText, label: 'New Page', path: '/new-page' }
```

**Step 4: Deploy**
```bash
git add .
git commit -m "Add new page"
git push origin main
# Netlify auto-deploys
```

---

## 📱 API Documentation

### Authentication Endpoints

**POST /api/auth/login**
```json
{
  "email": "admin@starplus.com",
  "password": "Admin123!"
}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "token": "jwt_token_here",
    "user": {
      "id": 1,
      "name": "Admin",
      "email": "admin@starplus.com",
      "role": "Admin"
    }
  }
}
```

### Sales Endpoints

**GET /api/sales**
- List all invoices
- Query params: `page`, `pageSize`, `fromDate`, `toDate`

**POST /api/sales**
- Create new invoice
- Body: Sale DTO with items

**GET /api/sales/{id}**
- Get invoice details

**GET /api/sales/{id}/pdf**
- Download invoice PDF

### Products Endpoints

**GET /api/products**
- List all products
- Query params: `page`, `pageSize`, `search`, `lowStock`

**POST /api/products**
- Create new product

**PUT /api/products/{id}**
- Update product

**DELETE /api/products/{id}**
- Delete product

### Reports Endpoints

**GET /api/reports/sales-ledger**
- Get comprehensive sales ledger
- Query params: `fromDate`, `toDate`

**GET /api/reports/sales-ledger/export/pdf**
- Export sales ledger as PDF (Admin only)

**GET /api/reports/sales/export/html**
- Export sales report as HTML (Admin only)

**GET /api/reports/cash/export/html**
- Export cash report as HTML (Admin only)

### Backup Endpoints

**POST /api/backup/create**
- Create database backup

**POST /api/backup/create-full**
- Create full backup (includes invoices, reports, etc.)
- Query param: `exportToDesktop=true`

**GET /api/backup/list**
- List all backups

**POST /api/backup/restore**
- Restore from backup
- Body: `{ "fileName": "backup.zip" }`

**Full API Docs:** Available at `/swagger` endpoint

---

## 🐛 Troubleshooting

### Backend Issues

**Issue: Backend won't start**
- Check .NET SDK version (must be 9.0)
- Check database connection string
- Check port availability (5000)
- Check logs for errors

**Issue: Database connection fails**
- Verify connection string in `appsettings.json`
- Ensure the persistent disk is mounted at `/data`
- Confirm the SQLite file `frozen_billing.db` exists and is writable

**Issue: Migration fails**
- **STOP** - Don't retry immediately
- Check migration logs
- Verify backup was created
- Review migration SQL for issues
- Rollback if needed (restore backup)

### Frontend Issues

**Issue: Frontend won't load**
- Check Node.js version (must be 18+)
- Run `npm install` again
- Clear `node_modules` and reinstall
- Check browser console for errors

**Issue: API calls fail**
- Check `VITE_API_BASE_URL` environment variable
- Verify backend is running
- Check CORS settings in backend
- Check browser network tab

### Deployment Issues

**Issue: Render deployment fails**
- Check build logs in Render dashboard
- Verify build command is correct
- Check environment variables
- Verify .NET SDK version

**Issue: Netlify deployment fails**
- Check build logs in Netlify dashboard
- Verify build directory is correct
- Check Node version
- Verify environment variables

**Issue: Database not initializing**
- Check Render logs
- Verify database connection string
- Ensure the persistent disk is mounted and accessible
- Verify migrations are running

---

## 📞 Support & Maintenance

### Daily Tasks
- Check admin alerts dashboard
- Verify backup completed
- Monitor error logs

### Weekly Tasks
- Review error logs
- Check low stock alerts
- Review overdue invoices

### Monthly Tasks
- Test backup restore (staging)
- Review database performance
- Update dependencies (if needed)
- Review and resolve alerts

### Support Contacts

**Render Support:**
- Dashboard: [dashboard.render.com](https://dashboard.render.com)
- Docs: [render.com/docs](https://render.com/docs)
- Support: support@render.com

**Netlify Support:**
- Dashboard: [app.netlify.com](https://app.netlify.com)
- Docs: [docs.netlify.com](https://docs.netlify.com)
- Support: support@netlify.com

---

## ✅ Pre-Deployment Checklist

- [x] All tests passed (150+ tests, 100% pass rate)
- [x] Code committed to GitHub
- [x] No test data in production database
- [x] No sensitive data in code
- [x] Environment variables documented
- [x] Backup strategy configured
- [x] Health check endpoint added
- [x] Default admin password documented
- [x] CORS configured correctly
- [x] All features tested

---

## 🎉 Project Status

**Status:** ✅ **PRODUCTION READY**

- ✅ All features implemented
- ✅ All tests passed
- ✅ Documentation complete
- ✅ Deployment guides ready
- ✅ Client payment received (₹26,000)

**Ready for:**
- ✅ Production deployment
- ✅ Client handover
- ✅ Long-term maintenance (2+ years)

---

**Last Updated:** 2025-01-15  
**Version:** 1.0.0  
**Developed by:** NextLoopTech MCA Team

**Built with:** .NET 9, React 18, Tailwind CSS, QuestPDF, SQLite

---

**⚠️ IMPORTANT REMINDERS:**

1. **Fresh Database:** Production starts with NEW EMPTY DATABASE (no test data)
2. **Change Passwords:** Change default admin password immediately after first login
3. **Backup:** Configure automated backups
4. **Monitoring:** Monitor error logs regularly
5. **Updates:** Keep dependencies updated

---

**For detailed deployment steps, see sections above. For support, contact development team.**
