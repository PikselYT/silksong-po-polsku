@echo off
title Spolszczenie Silksonga
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0uninstall.ps1" %*
