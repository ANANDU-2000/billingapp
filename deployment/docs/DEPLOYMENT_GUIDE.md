# 🚀 StarPlus POS - Complete Deployment Guide

## Table of Contents
1. [Pre-Deployment Checklist](#pre-deployment-checklist)
2. [Render Backend Deployment](#render-backend-deployment)
3. [Render Persistent Disk Setup](#render-persistent-disk-setup)
4. [Netlify Frontend Deployment](#netlify-frontend-deployment)
5. [Environment Variables](#environment-variables)
6. [Arabic Font Printing Fix](#arabic-font-printing-fix)
7. [Post-Deployment Verification](#post-deployment-verification)
8. [Rollback Plan](#rollback-plan)

---

## Pre-Deployment Checklist

- [ ] GitHub repository created and code pushed
- [ ] Database migration files reviewed
- [ ] Environment variables documented
- [ ] Arabic font files verified
- [ ] Backup script tested locally
- [ ] All tests passing (`dotnet test`, `npm test`)

---

## Render Backend Deployment

### Step 1: Create New Web Service

1. Go to [Render Dashboard](https://dashboard.render.com/)
2. Click **"New +"** → **"Web Service"**
3. Connect your GitHub repository: `StarPlus-POS-Billing`
4. Configure:
   - **Name**: `starplus-backend-api`
   - **Region**: `Singapore` (or closest to UAE)
   - **Branch**: `main` (production) or `staging` (test)
   - **Root Directory**: `backend/FrozenApi`
   - **Runtime**: `.NET`
   - **Build Command**: `dotnet publish -c Release -o out`
   - **Start Command**: `cd out && dotnet FrozenApi.dll`
   - **Instance Type**: `Starter ($7/mo)` or `Standard ($25/mo)`

### Step 2: Set Environment Variables

Click **"Environment"** tab and add:

```bash
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://0.0.0.0:10000
ConnectionStrings__DefaultConnection=Data Source=/data/frozen_billing.db
JWT__Secret=<GENERATE_RANDOM_64_CHAR_STRING>
JWT__Issuer=starplus-api
JWT__Audience=starplus-frontend
CORS__AllowedOrigins=https://your-frontend.netlify.app
```

**Generate JWT Secret:**
```bash
openssl rand -base64 64
```

### Step 3: Deploy

1. Click **"Create Web Service"**
2. Render will auto-deploy on every push to `main` branch
3. Monitor logs for errors
4. Wait for **"Live"** status (5-10 minutes first deploy)

### Step 4: Get Backend URL

- Your API will be at: `https://starplus-backend-api.onrender.com`
- Test: `https://starplus-backend-api.onrender.com/api/health`

---

## Render Persistent Disk Setup

### Step 1: Add Persistent Disk

1. In Render Dashboard → Backend service → **"Disks"**
2. Click **"Add Disk"**
3. Configure:
   - **Name**: `sqlite-data`
   - **Mount Path**: `/data`
   - **Size**: `1 GB` (increase as needed)
   - **Read/Write:** `Read-Write`
4. Click **"Save Disk"**

### Step 2: Verify Mount

1. Deploy (or redeploy) the service
2. Open Render Shell:
   ```bash
   ls -al /data
   ```
3. You should see (or after first run) `frozen_billing.db`
4. If missing, the application will create it on startup

### Step 3: Back Up the Disk

- Before migrations, copy `/data/frozen_billing.db` to a safe location
- Use the provided backup API (`POST /api/backup/create`) for automated zip backups

---

## Netlify Frontend Deployment

### Step 1: Create New Site

1. Go to [Netlify Dashboard](https://app.netlify.com/)
2. Click **"Add new site"** → **"Import an existing project"**
3. Connect GitHub repository
4. Configure:
   - **Branch to deploy**: `main`
   - **Base directory**: `frontend/frozen-ui`
   - **Build command**: `npm run build`
   - **Publish directory**: `frontend/frozen-ui/dist`
   - **Node version**: `18`

### Step 2: Environment Variables

Click **"Site settings"** → **"Environment variables"**:

```bash
VITE_API_URL=https://starplus-backend-api.onrender.com
```

### Step 3: Deploy

1. Click **"Deploy site"**
2. Netlify auto-deploys on every push to `main`
3. Wait for **"Published"** status (2-5 minutes)

### Step 4: Custom Domain (Optional)

1. Go to **"Domain management"**
2. Add custom domain: `billing.starplus.ae`
3. Configure DNS:
   ```
   CNAME billing starplus-frontend.netlify.app
   ```
4. Enable HTTPS (auto via Let's Encrypt)

### Step 5: Update Backend CORS

Update backend environment variable:
```bash
CORS__AllowedOrigins=https://starplus-frontend.netlify.app,https://billing.starplus.ae
```

---

## Environment Variables

### Backend (.NET API)

| Variable | Example | Required | Notes |
|----------|---------|----------|-------|
| `ASPNETCORE_ENVIRONMENT` | `Production` | ✅ | Use `Development` for staging |
| `ASPNETCORE_URLS` | `http://0.0.0.0:10000` | ✅ | Render default port |
| `ConnectionStrings__DefaultConnection` | `Data Source=/data/frozen_billing.db` | ✅ | SQLite file on persistent disk |
| `JWT__Secret` | `<64-char-random>` | ✅ | Generate with `openssl rand -base64 64` |
| `JWT__Issuer` | `starplus-api` | ✅ | |
| `JWT__Audience` | `starplus-frontend` | ✅ | |
| `CORS__AllowedOrigins` | `https://app.netlify.com` | ✅ | Comma-separated |

### Frontend (React + Vite)

| Variable | Example | Required |
|----------|---------|----------|
| `VITE_API_URL` | `https://api.render.com` | ✅ |

---

## Arabic Font Printing Fix

### Problem
Arabic text shows correctly on screen but prints as "????" or boxes.

### Root Cause
- Font not embedded in PDF
- Browser uses fallback font without Arabic glyphs
- Printer driver doesn't support Unicode rendering

### Solution

#### Step 1: Update Invoice Template HTML

**File**: `backend/FrozenApi/Templates/invoice-template.html`

Add to `<head>`:
```html
<meta charset="UTF-8">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8">

<style>
/* Embed Arabic Font */
@font-face {
    font-family: 'NotoKufiArabic';
    src: url('https://fonts.gstatic.com/s/notokufiarabic/v16/CSRp4ydQnPyaDxEXLFF6LZVLKrodhu8t57o1kDc5Wh5v3obPz5YMoR8.woff2') format('woff2');
    font-weight: 400;
    font-style: normal;
    unicode-range: U+0600-06FF, U+0750-077F, U+FB50-FDFF, U+FE70-FEFF;
}

@font-face {
    font-family: 'NotoKufiArabic';
    src: url('https://fonts.gstatic.com/s/notokufiarabic/v16/CSRp4ydQnPyaDxEXLFF6LZVLKrodhu8t57o1kDc5Wh5v3obP_5UMoR8.woff2') format('woff2');
    font-weight: 700;
    font-style: normal;
    unicode-range: U+0600-06FF, U+0750-077F, U+FB50-FDFF, U+FE70-FEFF;
}

/* Force Arabic Font */
body, * {
    font-family: 'NotoKufiArabic', 'Arial Unicode MS', 'Tahoma', sans-serif !important;
}

.arabic, [lang="ar"] {
    font-family: 'NotoKufiArabic', 'Arial Unicode MS', 'Tahoma', sans-serif !important;
    direction: rtl;
    text-align: right;
    unicode-bidi: embed;
}

/* Print-specific styles */
@media print {
    body, * {
        font-family: 'NotoKufiArabic', 'Arial Unicode MS', 'Tahoma', sans-serif !important;
    }
    .arabic {
        -webkit-print-color-adjust: exact;
        print-color-adjust: exact;
    }
}
</style>
```

#### Step 2: Update PDF Service (QuestPDF)

**File**: `backend/FrozenApi/Services/PdfService.cs`

```csharp
// At the top of class
QuestPDF.Settings.License = LicenseType.Community;
QuestPDF.Settings.EnableDebugging = false;
QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false; // Important for Arabic

// In GenerateInvoicePdfAsync method
.DefaultTextStyle(x => x
    .FontFamily("Arial Unicode MS", "Tahoma", "Segoe UI") // Fallback fonts
    .FontSize(10)
    .DirectionAuto() // Auto-detect RTL
)
```

#### Step 3: Add Font Files (Offline Fallback)

1. Download `NotoKufiArabic-Regular.ttf` from [Google Fonts](https://fonts.google.com/specimen/Noto+Kufi+Arabic)
2. Place in: `backend/FrozenApi/wwwroot/fonts/`
3. Update CSS:
   ```css
   @font-face {
       font-family: 'NotoKufiArabic';
       src: url('/fonts/NotoKufiArabic-Regular.ttf') format('truetype');
   }
   ```

#### Step 4: Test Printing

1. Generate invoice PDF
2. **Test on Screen**: Arabic should display correctly
3. **Test Print Preview**: Arabic should still be correct
4. **Test Actual Print**: Arabic prints correctly (not "????")
5. **Test Different Browsers**: Chrome, Edge, Firefox
6. **Test Different Printers**: Network printer, PDF printer

#### Step 5: Fallback (if still issues)

If Arabic still prints as "????":
- Convert Arabic text to **SVG paths** (vector graphics)
- Use **image-based rendering** for Arabic sections
- Enable **"Print as Image"** in PDF viewer settings

---

## Post-Deployment Verification

### Backend Health Check

```bash
# Test API health
curl https://starplus-backend-api.onrender.com/api/health

# Expected response:
{"status": "healthy", "timestamp": "2025-11-11T..."}
```

### Database Connection

```bash
# Test database query
curl https://starplus-backend-api.onrender.com/api/products?page=1&pageSize=5

# Should return products list (or empty array if no data)
```

### Login Test

```bash
curl -X POST https://starplus-backend-api.onrender.com/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@starplus.com","password":"Admin123!"}'

# Should return JWT token
```

### Frontend Load

1. Open: `https://starplus-frontend.netlify.app`
2. Verify: Login page loads
3. Verify: No console errors
4. Verify: Can login successfully

### Invoice PDF Test

1. Create test invoice
2. Click "Print Invoice"
3. **Verify Arabic text shows correctly**
4. **Print preview**: Arabic still correct
5. **Actual print**: Arabic prints correctly (not "????")

### Reports Test

1. Navigate to Reports page
2. Verify: Sales report loads
3. Verify: Data matches database
4. Verify: Charts render correctly

### Mobile Test

1. Open on mobile device
2. Verify: Responsive design works
3. Verify: POS page usable on tablet

---

## Rollback Plan

### Scenario 1: Bad Backend Deploy

**Symptoms**: API returns 500 errors, database connection fails

**Steps**:
1. Go to Render Dashboard → Backend service
2. Click **"Events"** tab
3. Find previous successful deploy
4. Click **"Rollback to this version"**
5. Confirm rollback
6. Monitor logs for success

### Scenario 2: Database Corruption

**Symptoms**: Data loss, incorrect balances, missing invoices

**Steps**:
1. **STOP ALL WRITES**: Disable backend service temporarily
2. Restore from latest backup:
   ```bash
   # Run restore script
   ./deployment/scripts/restore_backup.sh starplus-db-2025-11-11.sql
   ```
3. Verify data integrity:
   ```bash
   curl https://api/validation/detect-mismatches
   ```
4. Re-enable backend service

### Scenario 3: Frontend Breaking Change

**Symptoms**: White screen, JavaScript errors, UI not loading

**Steps**:
1. Go to Netlify Dashboard → Site
2. Click **"Deploys"** tab
3. Find last working deploy (marked "Published")
4. Click **"..."** → **"Publish deploy"**
5. Verify frontend loads correctly

### Scenario 4: Migration Failed

**Symptoms**: Database schema out of sync, missing columns

**Steps**:
1. SSH into Render backend:
   ```bash
   # Render Shell
   dotnet ef database update <PREVIOUS_MIGRATION_NAME>
   ```
2. Verify database state
3. Fix migration file
4. Re-run migration:
   ```bash
   dotnet ef database update
   ```

---

## Zero-Downtime Deploy Checklist

- [ ] Run backup before deploy: `./scripts/create_backup.sh`
- [ ] Test migration on staging database first
- [ ] Deploy backend during low-traffic hours (2-4 AM UAE time)
- [ ] Monitor error logs for 30 minutes post-deploy
- [ ] Run validation: `curl /api/validation/detect-mismatches`
- [ ] Test critical flows: Login → Create Invoice → Print → Payment
- [ ] Verify Arabic printing works
- [ ] Check reports load correctly
- [ ] Rollback if error rate > 1%

---

## Troubleshooting

### Issue: Backend Won't Start

**Check**:
```bash
# Render logs
tail -f /var/log/render/service.log

# Look for:
# - Missing environment variable
# - Database connection failed
# - Port binding error
```

**Fix**:
- Verify all environment variables set
- Test DB connection string locally
- Check port is 10000 (Render default)

### Issue: CORS Errors

**Symptoms**: Frontend can't call API, browser console shows "CORS policy"

**Fix**:
```bash
# Update backend environment
CORS__AllowedOrigins=https://your-frontend.netlify.app,https://custom-domain.com
```

### Issue: Arabic Prints as "????"

**Fix**: See [Arabic Font Printing Fix](#arabic-font-printing-fix) section above

---

**Deployment Complete! ✅**

Your StarPlus POS app is now live at:
- **Frontend**: https://starplus-frontend.netlify.app
- **Backend API**: https://starplus-backend-api.onrender.com
- **Database**: SQLite on Render persistent disk (automated backups)

Next: Set up [automated backups](./BACKUP_RESTORE.md) and [monitoring](./MAINTENANCE_PLAN.md).
