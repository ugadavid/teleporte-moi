@echo off
setlocal
set "atelier=%~dp0src\TeleporteMoi\bin\Release\net10.0-windows10.0.19041.0\TeleporteMoi.exe"
if not exist "%atelier%" (
    echo Atelier absent. Compilez depuis la racine du depot avec
    echo dotnet build src\TeleporteMoi -c Release
    pause
    exit /b 1
)
start "" "%atelier%" %*
