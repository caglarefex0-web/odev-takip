@echo off
title Odev Takip
cd /d "%~dp0uygulama" 2>nul
if not exist "%~dp0uygulama\OdevTakip.Api.exe" goto eksik

echo.
echo  Odev Takip baslatiliyor. Tarayici birazdan kendiliginden acilacak.
echo  Programi kapatmak icin bu pencereyi kapatin.
echo.
"%~dp0uygulama\OdevTakip.Api.exe" %*
if errorlevel 1 goto hata
exit /b 0

:eksik
echo.
echo  HATA: uygulama\OdevTakip.Api.exe bulunamadi.
echo  ZIP olarak indirdiyseniz once klasore cikartin: sag tik - Tumunu ayikla.
echo  Sonra cikan klasordeki BASLAT.bat dosyasina cift tiklayin.
echo.
pause
exit /b 1

:hata
echo.
echo  Program bir hatayla kapandi. Yukaridaki mesaji kontrol edin.
pause
exit /b 1
