@echo off
cd /d "%~dp0"
echo Deja esta ventana abierta mientras usas el sistema.
dotnet run --project Repuestos.API\Repuestos.API.csproj --launch-profile https
pause
