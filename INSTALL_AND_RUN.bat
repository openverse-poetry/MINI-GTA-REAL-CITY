@echo off
setlocal
title ZAVRIK CITY - Unity Project Setup
set "REPO=https://github.com/openverse-poetry/MINI-GTA-REAL-CITY"
set "ZIP=%TEMP%\ZAVRIK-CITY-main.zip"
set "EXTRACT=%TEMP%\ZAVRIK-CITY-EXTRACT"
set "DEST=%USERPROFILE%\Documents\ZAVRIK-CITY"

echo.
echo ============================================
echo   ZAVRIK CITY - Project Setup
echo ============================================
echo.
where curl >nul 2>nul || (echo curl is missing. Use Windows 10/11 or install curl.& pause & exit /b 1)
curl -L --fail "%REPO%/archive/refs/heads/main.zip" -o "%ZIP%"
if errorlevel 1 (
  echo Download failed. If the repository is private, sign in to GitHub and download the ZIP from the repository page.
  pause
  exit /b 1
)
if exist "%EXTRACT%" rmdir /s /q "%EXTRACT%"
powershell -NoProfile -ExecutionPolicy Bypass -Command "Expand-Archive -LiteralPath '%ZIP%' -DestinationPath '%EXTRACT%' -Force"
if errorlevel 1 (echo Extraction failed.& pause& exit /b 1)
if not exist "%DEST%" mkdir "%DEST%"
xcopy "%EXTRACT%\MINI-GTA-REAL-CITY-main\*" "%DEST%\" /E /I /Y >nul
if errorlevel 1 (echo Project copy failed.& pause& exit /b 1)
echo.
echo Project copied to: %DEST%
echo.
echo Open this folder in Unity Hub as an existing project.
echo Use Unity 2022.3.20f1 and install Windows Build Support (Mono).
echo After Unity opens and imports the project, run BUILD_WINDOWS_EXE.bat.
start "" "%DEST%"
pause
endlocal
