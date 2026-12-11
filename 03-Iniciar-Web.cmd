@echo off
cd /d "%~dp0"
echo Abre http://localhost:5500 en el navegador cuando aparezca Now listening.
echo Deja esta ventana abierta mientras usas el sistema.
dotnet run --project Repuestos.Web\Repuestos.Web.csproj
pause
