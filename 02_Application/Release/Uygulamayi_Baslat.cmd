@echo off
chcp 65001 >nul
title Araç Kiralama Yönetim Sistemi Başlatılıyor...
powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "%~dp0RunApp.ps1"
