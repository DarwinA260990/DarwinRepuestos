@echo off
cd /d "%~dp0"
echo Preparando Darwin Repuestos...
where dotnet >nul 2>nul
if errorlevel 1 goto sin_dotnet
dotnet tool restore
if errorlevel 1 goto error
dotnet build Repuestos.slnx -m:1
if errorlevel 1 goto error
dotnet dev-certs https --trust
if errorlevel 1 goto error
dotnet ef database update --project Repuestos.Infrastructure --startup-project Repuestos.API --no-build
if errorlevel 1 goto error
echo.
echo Preparacion completada. Abre 02-Iniciar-API.cmd y 03-Iniciar-Web.cmd.
pause
exit /b 0
:sin_dotnet
echo Instala el SDK .NET 10 desde Visual Studio Installer.
goto fin
:error
echo.
echo No se completo la preparacion. Copia el error y compartelo antes de continuar.
:fin
pause
exit /b 1
