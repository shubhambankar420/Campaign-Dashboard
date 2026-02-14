@echo off
REM Ad Campaign Dashboard - Frontend Startup Script (Windows)

echo ==========================================
echo Ad Campaign Dashboard - Frontend
echo ==========================================
echo.

REM Check if we're in the correct directory
if not exist "package.json" (
    echo ERROR: package.json not found!
    echo.
    echo You must run this script from the Frontend directory:
    echo   cd Frontend
    echo   start-frontend.bat
    echo.
    pause
    exit /b 1
)

echo [OK] Found package.json
echo.

REM Check if node is installed
where node >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Node.js not found!
    echo.
    echo Please install Node.js 18.x or higher from:
    echo   https://nodejs.org/
    echo.
    pause
    exit /b 1
)

for /f "tokens=*" %%i in ('node --version') do set NODE_VERSION=%%i
for /f "tokens=*" %%i in ('npm --version') do set NPM_VERSION=%%i
echo [OK] Node.js found: %NODE_VERSION%
echo [OK] npm found: %NPM_VERSION%
echo.

REM Install dependencies if node_modules doesn't exist
if not exist "node_modules" (
    echo Installing dependencies...
    call npm install
    echo.
)

echo Starting frontend development server...
echo    App will be available at: http://localhost:3000
echo    Press Ctrl+C to stop
echo.

REM Run the application
npm run dev
