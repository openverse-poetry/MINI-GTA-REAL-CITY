@echo off
setlocal
title MINI GTA REAL CITY - Setup
set "REPO=https://github.com/openverse-poetry/MINI-GTA-REAL-CITY-123"
set "ZIP=%TEMP%\MINI-GTA-REAL-CITY-123.zip"
set "EXTRACT=%TEMP%\MINI-GTA-EXTRACT"
set "DEST=%USERPROFILE%\Documents\MINI-GTA-REAL-CITY"

echo.
echo ===== MINI GTA: REAL CITY setup =====
echo Downloading repository archive...
where curl >nul 2>nul || (echo curl not found. Use Windows 10/11 or install curl.& pause & exit /b 1)
curl -L --fail "%REPO%/archive/refs/heads/main.zip" -o "%ZIP%"
if errorlevel 1 (
  echo Download failed. This repository is private; authenticate to GitHub in your browser and retry.
  pause
  exit /b 1
)
if exist "%EXTRACT%" rmdir /s /q "%EXTRACT%"
powershell -NoProfile -ExecutionPolicy Bypass -Command "Expand-Archive -LiteralPath '%ZIP%' -DestinationPath '%EXTRACT%' -Force"
if errorlevel 1 (echo Extraction failed.& pause& exit /b 1)
if not exist "%DEST%" mkdir "%DEST%"
xcopy "%EXTRACT%\MINI-GTA-REAL-CITY-123-main\*" "%DEST%\" /E /I /Y >nul
echo Project saved to: %DEST%
start "" "%DEST%"
start "" "roblox-studio:"
echo.
echo Studio launch requested. Follow INSTALL_GUIDE.md to place scripts.
echo A standard BAT cannot inject scripts into an open Studio session automatically.
pause
endlocal
