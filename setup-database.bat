@echo off
echo ============================================
echo Creating Database Migrations
echo ============================================
cd /d "%~dp0"

echo.
echo Step 1: Adding Initial Migration...
dotnet ef migrations add InitialCreate --project Foodic.Api

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Failed to create migration!
    echo Make sure:
    echo 1. You have Microsoft.EntityFrameworkCore.Design installed
    echo 2. You're in the correct directory
    pause
    exit /b 1
)

echo.
echo Step 2: Updating Database...
dotnet ef database update --project Foodic.Api

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Failed to update database!
    echo Make sure:
    echo 1. PostgreSQL is running
    echo 2. Connection string in appsettings.json is correct
    echo 3. The database user has proper permissions
    pause
    exit /b 1
)

echo.
echo ============================================
echo SUCCESS! Database created and migrated.
echo ============================================
echo.
pause
