@echo off
setlocal
cd /d "%~dp0"
if not exist "Build\Windows\ZAVRIK_CITY.exe" (
  echo ZAVRIK_CITY.exe was not found.
  echo Run BUILD_WINDOWS_EXE.bat first.
  pause
  exit /b 1
)
start "" "Build\Windows\ZAVRIK_CITY.exe"
endlocal
