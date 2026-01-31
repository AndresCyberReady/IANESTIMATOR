@echo off
echo ============================================
echo  Cabinet Estimator Installer Builder
echo ============================================
echo.

:: Set paths
set PROJECT_DIR=%~dp0
set ISCC_PATH="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"

:: Check if Inno Setup is installed
if not exist %ISCC_PATH% (
    echo ERROR: Inno Setup 6 not found at %ISCC_PATH%
    echo Please install Inno Setup 6 from https://jrsoftware.org/isdl.php
    echo.
    pause
    exit /b 1
)

:: Clean previous build
echo [1/4] Cleaning previous builds...
if exist "%PROJECT_DIR%bin\Release" rmdir /s /q "%PROJECT_DIR%bin\Release"
if exist "%PROJECT_DIR%InstallerOutput" rmdir /s /q "%PROJECT_DIR%InstallerOutput"

:: Build the project in Release mode
echo [2/4] Building project in Release mode...
dotnet build "%PROJECT_DIR%IANESTIMATOR.csproj" -c Release
if errorlevel 1 (
    echo ERROR: Build failed!
    pause
    exit /b 1
)

:: Publish as self-contained (includes .NET runtime)
echo [3/4] Publishing self-contained application...
dotnet publish "%PROJECT_DIR%IANESTIMATOR.csproj" -c Release -r win-x64 --self-contained true -o "%PROJECT_DIR%bin\Release\net9.0-windows\publish"
if errorlevel 1 (
    echo ERROR: Publish failed!
    pause
    exit /b 1
)

:: Create installer output directory
if not exist "%PROJECT_DIR%InstallerOutput" mkdir "%PROJECT_DIR%InstallerOutput"

:: Check if icon exists, create placeholder message if not
if not exist "%PROJECT_DIR%Resources\app.ico" (
    echo WARNING: No app.ico found in Resources folder.
    echo Creating installer without custom icon...
    echo.

    echo [4/4] Creating installer...
    %ISCC_PATH% "%PROJECT_DIR%Installer\setup_noicon.iss"
) else (
    echo [4/4] Creating installer...
    %ISCC_PATH% "%PROJECT_DIR%Installer\setup.iss"
)

if errorlevel 1 (
    echo ERROR: Installer creation failed!
    pause
    exit /b 1
)

echo.
echo ============================================
echo  SUCCESS! Installer created at:
echo  %PROJECT_DIR%InstallerOutput\CabinetEstimatorSetup.exe
echo ============================================
echo.
pause
