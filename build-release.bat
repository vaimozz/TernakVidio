@echo off
echo ========================================
echo TernakVidio Studio - Release Build
echo ========================================
echo.

echo Building Release version...
dotnet build --configuration Release

if errorlevel 1 (
    echo [ERROR] Build failed
    pause
    exit /b 1
)

echo.
echo ========================================
echo Build Complete!
echo ========================================
echo.
echo Output location:
echo   TernakVidioStudio\bin\Release\net8.0-windows\
echo.
echo To publish standalone executable:
echo   build-publish.bat
echo.
pause
