@echo off
title Spolszczenie Sea of Sorrow
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0uninstall.ps1" %*
