@echo off
echo ========================================
echo TernakVidio Studio - Setup Script
echo ========================================
echo.

REM Check .NET SDK
echo [1/4] Checking .NET SDK...
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo [ERROR] .NET SDK not found!
    echo Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
) else (
    echo [OK] .NET SDK found
)
echo.

REM Check FFmpeg
echo [2/4] Checking FFmpeg...
ffmpeg -version >nul 2>&1
if errorlevel 1 (
    echo [WARNING] FFmpeg not found!
    echo Video export will not work without FFmpeg
    echo Download from: https://www.gyan.dev/ffmpeg/builds/
    echo.
) else (
    echo [OK] FFmpeg found
)
echo.

REM Restore NuGet packages
echo [3/4] Restoring NuGet packages...
dotnet restore
if errorlevel 1 (
    echo [ERROR] Failed to restore packages
    pause
    exit /b 1
) else (
    echo [OK] Packages restored
)
echo.

REM Build project
echo [4/4] Building project...
dotnet build --configuration Debug
if errorlevel 1 (
    echo [ERROR] Build failed
    pause
    exit /b 1
) else (
    echo [OK] Build successful
)
echo.

echo ========================================
echo Setup Complete!
echo ========================================
echo.
echo To run the application:
echo   1. Open TernakVidioStudio.sln in Visual Studio
echo   2. Press F5 to run
echo.
echo Or use command line:
echo   dotnet run --project TernakVidioStudio
echo.
pause
