# IntelliQuery - End-to-End Build & Run Guide

This guide provides detailed steps to build and run the IntelliQuery system end-to-end, including infrastructure setup (Web Service + Database).

---

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [System Architecture](#system-architecture)
3. [Infrastructure Setup](#infrastructure-setup)
4. [Environment Variables Configuration](#environment-variables-configuration)
5. [Starting the System](#starting-the-system)
6. [Verification](#verification)

---

## Prerequisites

### Required Software

Install these tools before proceeding:

1. **Node.js** (v18+) - For running the web application
   - Download from: https://nodejs.org/
   - Verify installation: `node --version` and `npm --version`

2. **PostgreSQL** (for database)
   - Download from: https://www.postgresql.org/download/windows/
   - Or use Docker: `docker pull postgres`

3. **Git** (optional, for version control)

---

## System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                      IntelliQuery System                      │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌──────────────────────────────────────────────────────┐   │
│  │                PostgreSQL Database                     │   │
│  │              (Database Layer - Port 5432)              │   │
│  │     - intellisource database                           │   │
│  │     - Schema for orders, analytics                      │   │
│  └──────────────────────────────────────────────────────┘   │
│                            │                                  │
│                            ▼                                  │
│  ┌──────────────────────────────────────────────────────┐   │
│  │              IntelliQuery API Service                  │   │
│  │          (Backend - Port 3001)                         │   │
│  │     - Query Planning                                    │   │
│  │     - SQL Compilation                                   │   │
│  │     - AI Planning                                      │   │
│  └──────────────────────────────────────────────────────┘   │
│                            │                                  │
│                            ▼                                  │
│  ┌──────────────────────────────────────────────────────┐   │
│  │              IntelliQuery Web UI                       │   │
│  │          (Frontend - Port 5173)                        │   │
│  │     - Query Input                                      │   │
│  │     - Results Display                                  │   │
│  │     - Visualizations                                   │   │
│  └──────────────────────────────────────────────────────┘   │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

---

## Infrastructure Setup

### Option A: PostgreSQL Native Installation (Recommended)

#### Step 1: Install PostgreSQL

1. Download PostgreSQL from https://www.postgresql.org/download/windows/
2. Run the installer and follow the default settings:
   - Port: `5432`
   - Data directory: `C:\Program Files\PostgreSQL\<version>\data`
   - Superuser password: Choose a strong password (e.g., `Admin@123`)

#### Step 2: Create Database and Schema

```bash
# Navigate to PostgreSQL bin folder
cd "C:\Program Files\PostgreSQL\<version>\bin"

# Start PostgreSQL service as admin (run PowerShell as Administrator)
.\psql.exe -U postgres -c "CREATE DATABASE intellisource;"
.\psql.exe -U postgres -d intellisource -f C:\path\to\schema.sql

# Create initial schema with sample data
# Run this SQL command:
```

```sql
-- Initialize database schema and sample data
CREATE TABLE orders (
    order_id SERIAL PRIMARY KEY,
    order_date DATE NOT NULL,
    quantity INTEGER NOT NULL,
    unit_price DECIMAL(10,2) NOT NULL,
    discount DECIMAL(5,2) DEFAULT 0.00
);

-- Insert sample data
INSERT INTO orders (order_date, quantity, unit_price, discount) VALUES
    ('2024-01-01', 10, 50.00, 0.10),
    ('2024-02-01', 15, 55.00, 0.15),
    ('2024-03-01', 8, 60.00, 0.12);

-- Create analytics table
CREATE TABLE analytics (
    id SERIAL PRIMARY KEY,
    month DATE NOT NULL,
    revenue DECIMAL(12,2) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Insert sample analytics data
INSERT INTO analytics (month, revenue) VALUES
    ('2024-01', 450.00),
    ('2024-02', 637.00),
    ('2024-03', 890.00);

-- Create indexes
CREATE INDEX idx_orders_date ON orders(order_date);
CREATE INDEX idx_analytics_month ON analytics(month);
```

#### Step 3: Verify Database Connection

```bash
# Test connection in PowerShell as Administrator
.\psql.exe -U postgres -d intellisource -c "SELECT * FROM orders;"
```

---

### Option B: PostgreSQL with Docker (Alternative)

#### Step 1: Pull and Start PostgreSQL Container

```bash
# Create data directory for persistent storage
mkdir data
cd data

# Run PostgreSQL container
docker run --name postgres-intelliquery \
  -e POSTGRES_DB=intellisource \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=Admin@123 \
  -p 5432:5432 \
  -v $(pwd)/postgres-data:/var/lib/postgresql/data \
  -d postgres

# Wait for initialization (30 seconds)
sleep 30

# Create schema and sample data
docker exec -i postgres-intelliquery psql -U postgres -d intellisource > init.sql

# Paste the SQL from above into init.sql, then:
docker exec -i postgres-intelliquery psql -U postgres -d intellisource -f init.sql
```

---

## Environment Variables Configuration

### Step 1: Configure Application Settings

Create a `.env` file in the project root:

```bash
# Create .env file
cd C:\Users\a_kan\Documents\Projects\IntelliQuery
echo ".env" > .env
```

#### Option A: Using appsettings.json (Default)

Edit `C:/Users/a_kan/Documents/Projects/IntelliQuery/src/api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=intellisource;Username=postgres;Password=Admin@123",
    "AnalyticsConnection": "Host=localhost;Database=intellisource;Username=postgres;Password=Admin@123"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Features": {
    "EnableCatalogLookup": true,
    "EnableIntentPlanning": true,
    "EnableSqlCompilation": true,
    "EnableQueryCaching": false,
    "MaxQueryExecutionTimeMs": 30000
  },
  "AI": {
    "ServicesUrl": "http://localhost:3001",
    "TimeoutMs": 30000
  },
  "Security": {
    "EnableAuthentication": false,
    "RequireHttps": true
  }
}
```

#### Option B: Using .env File (Recommended for Development)

Create `.env` file in root directory:

```bash
cd C:\Users\a_kan\Documents\Projects\IntelliQuery
echo "# Database Connection" > .env
echo "DB_HOST=localhost" >> .env
echo "DB_NAME=intellisource" >> .env
echo "DB_USER=postgres" >> .env
echo "DB_PASSWORD=Admin@123" >> .env
echo "DB_PORT=5432" >> .env
echo "" >> .env
echo "# AI/ML Service URL (optional, default: localhost:3001)" >> .env
echo "AI_SERVICE_URL=http://localhost:3001" >> .env
echo "" >> .env
echo "# API Settings" >> .env
echo "API_PORT=3001" >> .env
echo "WEB_PORT=5173" >> .env
echo "" >> .env
echo "# Feature Flags" >> .env
echo "ENABLE_CATALOG_LOOKUP=true" >> .env
echo "ENABLE_INTENT_PLANNING=true" >> .env
echo "ENABLE_SQL_COMPILATION=true" >> .env
```

### Step 2: Update Application Configuration to Read from .env

Modify `appsettings.json` or create a configuration loader. Add this at the top of your main config file:

```json
{
  // Connection strings will be loaded from environment variables if not specified here
  "ConnectionStrings": {
    "DefaultConnection": "${DB_CONNECTION_STRING}",
    "AnalyticsConnection": "${ANALYTICS_CONNECTION_STRING}"
  }
}
```

---

## Starting the System

### Step-by-Step Startup Sequence

#### 1. Verify PostgreSQL is Running

```bash
# Check if PostgreSQL service is running (Windows)
netstat -ano | findstr :5432

# OR check Docker container
docker ps | grep postgres
```

If not running, start it:
- **Native**: Open Services → PostgreSQL-x64-<version> → Start
- **Docker**: `docker start postgres-intelliquery`

---

#### 2. Install Dependencies (if needed)

```bash
# Navigate to web directory
cd C:\Users\a_kan\Documents\Projects\IntelliQuery\web

# Install npm dependencies
npm install
```

---

#### 3. Start the Database (Ensure it's ready)

```bash
# Verify database exists and is accessible
.\psql.exe -U postgres -d intellisource -c "SELECT version();"
# Expected output: PostgreSQL x.x.x on x86-64-pc-win32-unknown, compiled by gcc...

# Test sample data query
.\psql.exe -U postgres -d intellisource -c "SELECT * FROM orders LIMIT 5;"
```

---

#### 4. Start the API Service (Backend)

Create a new file `C:\Users\a_kan\Documents\Projects\IntelliQuery\web\src\main.ts`:

```typescript
import app from './expressServer';
import { createServer } from 'http';

const PORT = process.env.API_PORT || 3001;

createServer(app).listen(PORT, () => {
  console.log(`API Service started on http://localhost:${PORT}`);
  console.log('Endpoints:');
  console.log('  POST /plan - Create query plan');
  console.log('  POST /execute - Execute query and return results');
});
```

Update `package.json`:

```json
{
  "scripts": {
    "start": "tsx src/main.ts",
    "dev": "tsx watch src/main.ts"
  }
}
```

Start the API service:

```bash
# Start in development mode with hot reload
npm run dev

# Output should show:
# [API Service] API Service started on http://localhost:3001
```

---

#### 5. Start the Web UI (Frontend)

Open a new terminal and navigate to web directory:

```bash
cd C:\Users\a_kan\Documents\Projects\IntelliQuery\web

# Start the Vite dev server
npm run dev
```

---

## Verification

### Step 1: Check All Services are Running

Expected ports in use:
- **PostgreSQL**: Port `5432`
- **API Service**: Port `3001`
- **Web UI**: Port `5173` (or specified port)

```bash
# Verify all services are running
netstat -ano | findstr "5432 3001 5173"
```

---

### Step 2: Test API Endpoints

Using PowerShell or curl:

```powershell
# Test POST /plan endpoint
Invoke-RestMethod -Method POST -Uri "http://localhost:3001/plan" `
  -ContentType "application/json" `
  -Body '{"query": "SELECT * FROM orders"}'

# Expected response:
# {
#   planId: 'plan-1',
#   message: 'Plan created'
# }
```

---

### Step 3: Test Web UI in Browser

1. Open browser and navigate to the URL shown in terminal (typically `http://localhost:5173`)
2. You should see the IntelliQuery web interface
3. Try entering a query like `SELECT * FROM orders`
4. Execute the query
5. Check results display

---

### Step 4: Complete End-to-End Test

```powershell
# Full test workflow
Write-Host "=== Testing Database ==="
.\psql.exe -U postgres -d intellisource -c "SELECT * FROM orders;"

Write-Host "`n=== Testing API Plan ==="
Invoke-RestMethod -Method POST -Uri "http://localhost:3001/plan" `
  -ContentType "application/json" `
  -Body '{"query": "SELECT order_date, SUM(quantity) as total_orders FROM orders GROUP BY order_date"}'

Write-Host "`n=== Testing API Execute ==="
Invoke-RestMethod -Method POST -Uri "http://localhost:3001/execute" `
  -ContentType "application/json" `
  -Body '{"planId": "plan-1"}'

Write-Host "`n=== All services running! ==="`n
```

---

## Troubleshooting

### Common Issues

#### Issue 1: Port Already in Use

```bash
# Check what's using port 3001/5173/5432
netstat -ano | findstr :3001
netstat -ano | findstr :5173

# Kill the process (replace PID with actual number)
taskkill /PID <PID> /F
```

#### Issue 2: PostgreSQL Connection Failed

```bash
# Verify connection string format
# Should be: Host=localhost;Database=...
.\psql.exe -U postgres -h localhost -p 5432 -d intellisource -c "SELECT 1;"
```

#### Issue 3: CORS Errors in Browser

If you get CORS errors, create/update a CORS middleware configuration in your Express app.

---

## Production Deployment Checklist

Before deploying to production:

- [ ] Change default PostgreSQL password
- [ ] Enable HTTPS (`Security.RequireHttps = true`)
- [ ] Set up proper logging and error monitoring
- [ ] Configure firewall rules (ports 5432, 3001, 5173)
- [ ] Backup database regularly
- [ ] Disable debug mode

---

## Quick Start Script (Optional)

Create `C:\Users\a_kan\Documents\Projects\IntelliQuery\start-system.ps1`:

```powershell
# Check PostgreSQL is running
Write-Host "Checking PostgreSQL..." -ForegroundColor Green
$pgProcess = Get-Process | Where-Object {$_.ProcessName -eq 'postgres.exe'}
if (-not $pgProcess) {
    Write-Host "PostgreSQL not found. Please start PostgreSQL service first." -ForegroundColor Red
    exit 1
}

# Check dependencies
Write-Host "`nChecking npm..." -ForegroundColor Green
npm --version | Out-Null || { Write-Host "Node.js/npm not installed" -ForegroundColor Red; exit 1 }

# Install dependencies if needed
if (-not (Test-Path "web\node_modules")) {
    Write-Host "`nInstalling web dependencies..." -ForegroundColor Cyan
    cd web
    npm install
    cd ..
}

Write-Host "`nStarting system..." -ForegroundColor Green
Write-Host "1. PostgreSQL: Running (verify service is started)"
Write-Host "2. API Service: Will start on port 3001"
Write-Host "3. Web UI: Will start on port 5173`n"

# Start API in background
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd web; npm run dev"
Start-Sleep -Seconds 3

# Open browser
Write-Host "`nOpening Web UI in browser..."
Start-Process "http://localhost:5173"
```

Run with PowerShell (as Administrator):
```powershell
.\start-system.ps1
```

---

## Summary of Ports and Services

| Service | Port | Protocol | Description |
|---------|------|----------|-------------|
| PostgreSQL | 5432 | TCP | Database server |
| API Service | 3001 | HTTP/JSON | Query planning & execution |
| Web UI | 5173 | HTTP | React/Vite frontend |

---

## Next Steps After Running

Once the system is running:

1. **Explore the UI**: Try different SQL queries
2. **Monitor logs**: Watch terminal output for any errors
3. **Test scenarios**: Try complex joins, aggregations, filters
4. **Check database**: Run custom queries in psql to verify data access

---

## Support

For issues:
- Check PostgreSQL service status
- Verify connection strings in appsettings.json
- Review error logs in terminal output
- Ensure all required dependencies are installed
