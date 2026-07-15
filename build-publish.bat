@echo off
echo ========================================
echo TernakVidio Studio - Publish Standalone
echo ========================================
echo.

echo Publishing standalone executable for Windows x64...
echo This will create a self-contained application.
echo.

dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true

if errorlevel 1 (
    echo [ERROR] Publish failed
    pause
    exit /b 1
)

echo.
echo ========================================
echo Publish Complete!
echo ========================================
echo.
echo Output location:
echo   TernakVidioStudio\bin\Release\net8.0-windows\win-x64\publish\
echo.
echo The published folder contains a standalone executable
echo that can run without .NET SDK installed.
echo.
echo IMPORTANT: Don't forget to include FFmpeg in your distribution!
echo.
pause
