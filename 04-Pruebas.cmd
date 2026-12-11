@echo off
cd /d "%~dp0"
dotnet build Repuestos.Tests\Repuestos.Tests.csproj -m:1
if errorlevel 1 goto fin
dotnet run --project Repuestos.Tests\Repuestos.Tests.csproj --no-build
:fin
pause
