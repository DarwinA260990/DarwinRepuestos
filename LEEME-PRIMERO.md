# Cómo incorporar y ejecutar esta versión

Este paquete contiene el código final preparado a partir de la versión de servicios que enviaste. Antes de entregar, falta ejecutarlo con LocalDB en tu PC y publicarlo en GitHub.

## 1. Conservar tu historial y crear una rama

Cierra los CMD que estén ejecutando API o web con Ctrl+C. Abre un CMD y ejecuta una línea a la vez:

```bat
cd /d "C:\Users\luric\Desktop\Repuestos Darwin\Repositorio"
git status --short --branch
```

Si aparecen archivos modificados de tu trabajo anterior, guárdalos antes de cambiar de rama. Si está limpio, continúa:

```bat
git switch feature/capa-servicios
git switch -c feature/proyecto-final
```

Si `feature/proyecto-final` ya existe, usa `git switch feature/proyecto-final` en lugar de crearla nuevamente.

## 2. Copiar los archivos

Extrae el ZIP en una carpeta aparte. Abre la carpeta **DarwinRepuestos** extraída y copia **su contenido** dentro de tu carpeta **Repositorio**. Acepta reemplazar los archivos con el mismo nombre. La solución `Repuestos.slnx` debe quedar directamente dentro de Repositorio, no dentro de una carpeta DarwinRepuestos adicional.

Este paquete no contiene una carpeta de historial Git. Copiar su contenido conserva el historial del repositorio existente. No elimines la carpeta Repositorio ni clones otro repositorio dentro de ella.

## 3. Preparar y abrir

1. En Repositorio, abre `01-Preparar.cmd` con doble clic y espera el mensaje de preparación completada. Si aparece un error, conserva el mensaje antes de seguir.
2. Abre `02-Iniciar-API.cmd` y déjalo abierto. Debe indicar `Now listening on: https://localhost:7123`.
3. Abre `03-Iniciar-Web.cmd` y déjalo abierto. Debe indicar el puerto 5500.
4. Entra en http://localhost:5500. Si falla la conexión, abre https://localhost:7123/api/salud y comprueba el certificado de desarrollo.
5. Crea marca, repuesto y cliente. Registra una venta, comprueba el inventario y abre la factura.

No pegues peticiones curl después del comando dotnet run en la misma línea. Mientras un servidor está abierto, su CMD está ocupado y eso es normal.

## 4. Comprobar y subir

Puedes ejecutar `04-Pruebas.cmd` para repetir las pruebas aisladas. Luego, desde un CMD situado en Repositorio:

```bat
git status --short --branch
git add Repuestos.slnx Repuestos.API Repuestos.Domain Repuestos.Infrastructure Repuestos.Application Repuestos.Web Repuestos.Tests docs README.md LEEME-PRIMERO.md dotnet-tools.json 01-Preparar.cmd 02-Iniciar-API.cmd 03-Iniciar-Web.cmd 04-Pruebas.cmd
git diff --cached --stat
git commit -m "Completa gestor de ventas con clientes, facturacion e interfaz web"
git push -u origin feature/proyecto-final
```

Si aparece un error 403, iniciar sesión en GitHub con **DarwinA260990**, como en las tareas anteriores.

## 5. Entregar

Después de comprobar que los archivos aparecen en GitHub, entregar:

https://github.com/DarwinA260990/DarwinRepuestos/tree/feature/proyecto-final

Adjuntar el documento de requerimientos PDF o Word que está en docs. La presentación PDF está en docs y la versión editable está enlazada en README. Revisa el nombre de autor y completa tu nombre académico, matrícula y asignatura si tu profesor los exige.
