@echo off
setlocal
title ZAVRIK CITY - Build Windows EXE
cd /d "%~dp0"
set "UNITY_EXE=%UNITY_EDITOR%"
if not defined UNITY_EXE (
  if exist "C:\Program Files\Unity\Hub\Editor\2022.3.20f1\Editor\Unity.exe" set "UNITY_EXE=C:\Program Files\Unity\Hub\Editor\2022.3.20f1\Editor\Unity.exe"
)
if not defined UNITY_EXE (
  for /d %%V in ("C:\Program Files\Unity\Hub\Editor\2022.3.*") do if not defined UNITY_EXE if exist "%%~fV\Editor\Unity.exe" set "UNITY_EXE=%%~fV\Editor\Unity.exe"
)
if not defined UNITY_EXE (
  for /f "delims=" %%U in ('where Unity.exe 2^>nul') do if not defined UNITY_EXE set "UNITY_EXE=%%U"
)
if not defined UNITY_EXE (
  echo Unity Editor was not found.
  echo Install Unity 2022.3 LTS with Windows Build Support, or set UNITY_EDITOR to the full path of Unity.exe.
  pause
  exit /b 1
)
if not exist "%UNITY_EXE%" (
  echo Unity executable does not exist: %UNITY_EXE%
  pause
  exit /b 1
)
if not exist "Build" mkdir "Build"
echo.
echo ============================================
echo   ZAVRIK CITY - Windows x64 build
echo ============================================
echo Using: %UNITY_EXE%
echo.
"%UNITY_EXE%" -batchmode -quit -buildTarget StandaloneWindows64 -projectPath "%CD%" -executeMethod MiniGTA.EditorTools.ZavrikBuildTools.BuildWindows64FromCommandLine -logFile "%CD%\Build\build.log"
set "BUILD_EXIT=%ERRORLEVEL%"
if not "%BUILD_EXIT%"=="0" (
  echo.
  echo BUILD FAILED. Read Build\build.log for the Unity error.
  echo Check that Windows Build Support is installed in Unity Hub.
  pause
  exit /b %BUILD_EXIT%
)
if not exist "Build\Windows\ZAVRIK_CITY.exe" (
  echo Unity returned without an EXE. Read Build\build.log.
  pause
  exit /b 1
)
echo.
echo BUILD SUCCESS: Build\Windows\ZAVRIK_CITY.exe
start "" "%CD%\Build\Windows"
echo The build folder is open. Run ZAVRIK_CITY.exe.
pause
endlocal
