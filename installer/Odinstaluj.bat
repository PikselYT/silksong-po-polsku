@echo off
title Spolszczenie Silksonga
rem Skrypt moze lezec w folderze moda, ktory zaraz usunie. Dlatego dziala z kopii w folderze tymczasowym,
rem a ostatnia linia konczy plik bez czytania go ponownie (po odinstalowaniu tego pliku juz nie ma).
copy /y "%~dp0uninstall.ps1" "%TEMP%\silksongpl-uninstall.ps1" >nul
set "SPL_FROM=%~dp0."
cd /d "%TEMP%"
powershell -NoProfile -ExecutionPolicy Bypass -File "%TEMP%\silksongpl-uninstall.ps1" -From "%SPL_FROM%" %* & del "%TEMP%\silksongpl-uninstall.ps1" & (goto) 2>nul
