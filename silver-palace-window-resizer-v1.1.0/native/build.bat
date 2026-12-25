@echo off
setlocal
pushd "%~dp0" >nul

rem Locate g++ in this order: MINGW_BIN / PATH / common install folders.
set "GXX="
if defined MINGW_BIN if exist "%MINGW_BIN%\g++.exe" set "GXX=%MINGW_BIN%\g++.exe"
if not defined GXX for /f "delims=" %%I in ('where g++.exe 2^>nul') do if not defined GXX set "GXX=%%~fI"
if not defined GXX for %%D in (C:\msys64\mingw64\bin C:\msys64\ucrt64\bin C:\mingw64\bin "%ProgramFiles%\mingw64\bin") do if not defined GXX if exist "%%~D\g++.exe" set "GXX=%%~D\g++.exe"

if not defined GXX (
  echo [FAILED] g++ was not found. Install MinGW-w64, add its bin folder to PATH,
  echo          or set MINGW_BIN to that folder before running this script.
  popd >nul
  exit /b 1
)

echo Using "%GXX%"
rem MinGW's driver also needs its own bin directory on PATH for the compiler runtime.
for %%I in ("%GXX%") do set "GXX_DIR=%%~dpI"
set "PATH=%GXX_DIR%;%PATH%"
"%GXX%" -std=c++17 -O2 -shared -static-libgcc -static-libstdc++ -DNDEBUG ^
  -o SilverPalaceWindow.dll SilverPalaceWindow.cpp ^
  -luser32 -lgdi32 -lkernel32 -Wl,--out-implib,libSilverPalaceWindow.a

if errorlevel 1 (
  echo [FAILED] C++ module build failed.
  popd >nul
  exit /b 1
)

echo [OK] SilverPalaceWindow.dll built.
popd >nul
exit /b 0
