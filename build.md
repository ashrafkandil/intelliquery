IntelliQuery - Complete Deployment Guide 🚀
Prerequisites - Install Required Software
# 1. Python 3.10+
brew install python@3.10
python3 --version

# 2. Node.js 18+
brew install node@18
node --version && npm --version

# 3. .NET SDK 8.0
brew install dotnet-sdk-8.0
dotnet --version

# 4. PostgreSQL (Optional - for production)
brew install postgresql@16
Clone Repository
cd /Users/a_kan/Documents/Projects
git clone https://github.com/your-repo/intelliquery.git
cd intelliquery
Option A: Quick Start with SQLite (5 minutes - Recommended for Development)
Step 1: Create .env File
cat > .env << 'EOF'
ANALYTICS_CONNECTION_STRING="Data Source=/tmp/intellisource.db;"
API_URL=http://localhost:5000
AI_SERVICES_URL=http://localhost:3002
LOG_LEVEL=Information
EOF
Step 2: Create Python Virtual Environment
cd /Users/a_kan/Documents/Projects/IntelliQuery/src/ai/src
python3 -m venv venv
source venv/bin/activate
pip install -r requirements.txt
pip list | grep aiohttp  # Verify installation
Step 3: Build C# API Project
cd /Users/a_kan/Documents/Projects/IntelliQuery/src/api/IntelliQuery.Api
dotnet restore
dotnet build --configuration Release
Deploying the Database (SQLite - Automatic)
Initialize Database
cd /Users/a_kan/Documents/Projects/IntelliQuery/src/api/IntelliQuery.Api
export ANALYTICS_CONNECTION_STRING="Data Source=/tmp/intellisource.db;"
dotnet ef database update --startup-project .
dotnet ef migrations list  # Verify tables created

Database Location: /tmp/intellisource.db (created automatically)

Starting All Services (3 Terminal Windows)
Terminal 2: Start AI Services (Background Process)
cd /Users/a_kan/Documents/Projects/IntelliQuery/src/ai/src
source venv/bin/activate
nohup python ai_server.py > /tmp/ai_services.log 2>&1 &
ps aux | grep ai_server | grep -v grep
tail -f /tmp/ai_services.log  # Monitor startup logs
Terminal 3: Start API Service
cd /Users/a_kan/Documents/Projects/IntelliQuery/src/api/IntelliQuery.Api
export ANALYTICS_CONNECTION_STRING="Data Source=/tmp/intellisource.db;"
dotnet build --configuration Release
dotnet run --configuration Release
Verify All Services are Running
# AI Services health check
curl http://localhost:3002/health
# Expected: {"status":"ok","service":"ai-services"}

# API Service health check
curl http://localhost:5000/health  
# Expected: {"status":"ok","api":"intelliquery-api"}

# Check running processes
ps aux | grep -E "(ai_server|IntelliQuery)" | grep -v grep
Test with Queries
# Query 1: Monthly revenue trends
curl -X POST http://localhost:5000/query \
  -H "Content-Type: application/json" \
  -d '{"question": "Show me monthly revenue trends"}'

# Query 2: Customer analysis
curl -X POST http://localhost:5000/query \
  -H "Content-Type: application/json" \
  -d '{"question": "Which customer segment has highest lifetime value?"}'

# Query 3: Budget comparison
curl -X POST http://localhost:5000/query \
  -H "Content-Type: application/json" \
  -d '{"question": "What is our Q3 performance compared to budget?"}'

Expected response format:

{
  "status": "success",
  "data": {...},
  "sql": "SELECT ...",
  "execution_time_ms": 145
}
Quick Start Script (Copy to start-all.sh)
#!/bin/bash
# start-all.sh - Quick start script for IntelliQuery

set -e
echo "🚀 Starting IntelliQuery System..."

echo "[1/3] Building C# API project..."
cd /Users/a_kan/Documents/Projects/IntelliQuery/src/api/IntelliQuery.Api
export ANALYTICS_CONNECTION_STRING="Data Source=/tmp/intellisource.db;"
dotnet build --configuration Release 2>&1 | grep -E "(error|Build succeeded)"
dotnet ef database update --startup-project .

echo "[2/3] Starting AI Services..."
cd /Users/a_kan/Documents/Projects/IntelliQuery/src/ai/src
source venv/bin/activate
nohup python ai_server.py > /tmp/ai_services.log 2>&1 &
echo "AI Server PID: $!"

echo "[3/3] Starting API Service..."
dotnet run --configuration Release

echo ""
echo "🎉 All services started!"
echo ""
echo "Health checks:"
echo "  AI Services: http://localhost:3002/health"
echo "  API Service: http://localhost:5000/health"

Usage: chmod +x start-all.sh && ./start-all.sh

Troubleshooting
AI Services Not Starting
tail -f /tmp/ai_services.log
# Common fixes:
# - Activate venv: source venv/bin/activate
# - Install deps: pip install -r requirements.txt
# - Check port: lsof -i :3002
Database Connection Errors
ls -la /tmp/intellisource.db  # Verify file exists
dotnet ef database update --startup-project .  # Re-run migrations
API Service Not Responding
ps aux | grep IntelliQuery.Api  # Check process running
tail -f /tmp/intelliquery_api.log  # View logs (if configured)
dotnet build --configuration Release  # Rebuild if needed
Production Setup (Optional - PostgreSQL)
Install PostgreSQL
brew install postgresql@16
brew services start postgresql@16
psql -U postgres -c "CREATE DATABASE intellisource;"
psql -U postgres -c "CREATE USER intelliuser WITH PASSWORD 'YourStrongPassword!';"
psql -U postgres -c "GRANT ALL ON DATABASE intellisource TO intelliuser;"
Production .env file:
cat > .env << 'EOF'
ANALYTICS_CONNECTION_STRING="Host=localhost;Database=intellisource;Username=intelliuser;Password=YourStrongPassword!"
API_URL=http://localhost:5000
AI_SERVICES_URL=http://localhost:3002
LOG_LEVEL=Warning
EOF
Production database migration:
cd /Users/a_kan/Documents/Projects/IntelliQuery/src/api/IntelliQuery.Api
export ANALYTICS_CONNECTION_STRING="Host=localhost;Database=intellisource;Username=intelliuser;Password=YourStrongPassword!"
dotnet ef database update --startup-project . --configuration Release
Health Check Commands
# Test AI Services
curl http://localhost:3002/health

# Test API Service
curl http://localhost:5000/health

# Test a query
curl -X POST http://localhost:5000/query \
  -H "Content-Type: application/json" \
  -d '{"question": "Hello"}'
Summary of Required Services
Service	Port	Purpose	How to Start
SQLite DB	N/A	Data storage (auto-created)	dotnet ef database update
AI Services	3002	AI/ML inference backend	python ai_server.py &
API Service	5000	Main REST API endpoint	dotnet run

You're now ready to query your data!