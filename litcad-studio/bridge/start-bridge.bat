@echo off
title LitCAD Studio Bridge - ZCCAD INI live sync
cd /d %~dp0
set INI=C:\Users\Pongo\Downloads\3D Print Software S528\3D Print Software S528\S528\GcodePara.ini
echo Menjalankan bridge dengan INI:
echo %INI%
echo.
where py >nul 2>&1
if %ERRORLEVEL%==0 (
  py -3 watch_ini.py --ini "%INI%"
) else (
  python watch_ini.py --ini "%INI%"
)
echo.
echo Bridge berhenti. Tekan tombol apa saja untuk tutup.
pause >nul
