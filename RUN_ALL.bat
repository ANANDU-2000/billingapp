@echo off
title Frozen Billing - One Click Start (SQLite)
echo === Frozen Billing - One Click Start ===
echo.

REM Ensure frontend env exists
IF NOT EXIST "frontend\frozen-ui\.env" (
  echo Creating frontend .env from example...
  copy "frontend\frozen-ui\env.example" "frontend\frozen-ui\.env" >nul
)

REM Use SQLite appsettings for fastest start
echo Configuring backend for SQLite...
copy /Y "backend\FrozenApi\appsettings.SQLite.json" "backend\FrozenApi\appsettings.json" >nul

REM Start Backend on port 5000
echo Starting Backend API on http://localhost:5000 ...
start "Backend API" cmd /k "cd backend/FrozenApi && set ASPNETCORE_ENVIRONMENT=Development && set ASPNETCORE_URLS=http://localhost:5000 && dotnet restore && dotnet run"

REM Give backend time
timeout /t 10 /nobreak >nul

REM Start Frontend on 5173
echo Starting Frontend on http://localhost:5173 ...
start "Frontend" cmd /k "cd frontend/frozen-ui && npm install && npm run dev"

echo.
echo Open http://localhost:5173 in your browser.
echo Swagger: http://localhost:5000/swagger   |   Health: http://localhost:5000/api/status
echo Login: admin / admin123
echo.
echo Windows SmartScreen may ask permission; choose 'Run anyway'.
echo.
pause


