# Darwin Repuestos

Aplicación web académica para administrar una tienda de repuestos. Incluye marcas, inventario, clientes, ventas con detalle y comprobantes imprimibles.

![Resumen del sistema](docs/capturas/resumen.png)

## Requisitos

- Windows con SDK .NET 10 (Visual Studio 2026 puede instalarlo).
- SQL Server Express LocalDB, instancia `MSSQLLocalDB`.
- Navegador y conexión a Internet para restaurar NuGet.

## Inicio rápido

Desde la raíz del proyecto:

1. Ejecutar `01-Preparar.cmd`. Aplica las migraciones a `RepuestosDB` y configura el certificado de desarrollo.
2. Abrir `02-Iniciar-API.cmd` y dejar su ventana abierta.
3. Abrir `03-Iniciar-Web.cmd` y dejar su ventana abierta.
4. Visitar **http://localhost:5500**.

Comprobar la API en **https://localhost:7123/api/salud**. Si el navegador indica un problema con el certificado local, ejecutar `dotnet dev-certs https --trust` y volver a abrir el navegador.

La conexión está en `Repuestos.API/appsettings.json`, clave `ConnectionStrings:DefaultConnection`. La configuración predeterminada usa autenticación de Windows y LocalDB. No contiene contraseñas.

### Comandos equivalentes en CMD

Ejecutar cada línea por separado desde la raíz. El comando `dotnet run` mantiene ocupado el CMD porque el servidor está funcionando. Usar **dos ventanas diferentes** para API y web.

```bat
dotnet tool restore
dotnet build Repuestos.slnx -m:1
dotnet dev-certs https --trust
dotnet ef database update --project Repuestos.Infrastructure --startup-project Repuestos.API --no-build
```

Primera ventana:

```bat
dotnet run --project Repuestos.API\Repuestos.API.csproj --launch-profile https
```

Segunda ventana:

```bat
dotnet run --project Repuestos.Web\Repuestos.Web.csproj
```

Para detener un servidor, pulsar `Ctrl+C` en su ventana.

## Cómo usarlo

1. Crear una marca.
2. Crear un repuesto con marca, código único, precio y existencias.
3. Registrar un cliente con documento único, teléfono y dirección.
4. Abrir Ventas, seleccionar cliente y agregar productos con sus cantidades.
5. Confirmar. El servidor calcula el total y descuenta las existencias.
6. Abrir el comprobante e imprimirlo, o guardarlo como PDF desde la ventana de impresión del navegador.

El resumen muestra ventas, importe vendido, clientes y productos con hasta cinco unidades. Los buscadores filtran inventario y clientes.

## Capas

| Proyecto | Responsabilidad |
| --- | --- |
| `Repuestos.Domain` | Core, entidades e interfaces Repository |
| `Repuestos.Infrastructure` | Context, repositorios EF Core y migraciones |
| `Repuestos.Application` | Contract, Dtos y Services con validaciones |
| `Repuestos.API` | Controllers, configuración HTTP, CORS y dependencias |
| `Repuestos.Web` | Frontend HTML/CSS/JavaScript puro en un servidor separado |
| `Repuestos.Tests` | Verificación de integración con SQLite temporal |

Domain no depende de las demás capas. Application e Infrastructure dependen de Domain. API compone los servicios y repositorios. Web consume la API mediante `fetch`, sin acceder directamente a la base de datos.

### Arquitectura distribuida

El navegador usa la web en el puerto 5500 y realiza peticiones HTTP/JSON a la API HTTPS del puerto 7123. La API accede a SQL Server. El frontend y la API se ejecutan en procesos independientes, aunque la demostración local utiliza un solo equipo.

Para ejecutarlos en máquinas distintas: cambiar la constante `API` de `Repuestos.Web/wwwroot/app.js`, las direcciones de escucha, los orígenes CORS de `Repuestos.API/Program.cs` y la cadena de conexión a una instancia accesible de SQL Server. LocalDB se usa para la entrega local, no como servidor de base de datos en red.

## Modelo y reglas de negocio

![Diagrama de clases](docs/modelo-clases.png)

- Marca tiene muchos repuestos. Cliente tiene muchas ventas.
- Venta contiene detalles; cada detalle corresponde a un repuesto.
- Cada venta requiere de 1 a 100 líneas, con cantidades positivas y stock suficiente.
- El servidor usa los precios de la base de datos. El cliente HTTP no decide el importe.
- Las líneas del mismo repuesto se agrupan antes de comprobar el inventario.
- Venta e inventario se guardan en una transacción serializable. Un error revierte la operación completa.
- La versión de concurrencia `rowversion` protege las actualizaciones de repuestos ante modificaciones simultáneas dentro de una operación.
- Las facturas conservan el precio y los datos del cliente originales.
- No se permite eliminar marcas con repuestos ni clientes o repuestos facturados.
- Las ventas emitidas se consultan, sin edición ni eliminación.

## POO

- Clases concretas: Marca, Repuesto, Cliente, Venta y DetalleVenta.
- Constructores: Cliente inicializa datos personales; Venta y DetalleVenta capturan datos históricos.
- Abstracción: Persona declara `ObtenerIdentificacion()`.
- Herencia y polimorfismo: Cliente hereda Persona e implementa el método con `override`.
- Sobrecarga: `Venta.CalcularTotal()` y `Venta.CalcularTotal(IEnumerable<DetalleVenta>)`.
- Interfaces: servicios y repositorios se registran mediante inyección de dependencias.

## Endpoints

| Recurso | Operaciones |
| --- | --- |
| `/api/Marcas` | GET, POST |
| `/api/Marcas/{id}` | GET, PUT, DELETE |
| `/api/Repuestos` | GET, POST |
| `/api/Repuestos/{id}` | GET, PUT, DELETE |
| `/api/Clientes` | GET, POST |
| `/api/Clientes/{id}` | GET, PUT, DELETE |
| `/api/Ventas` | GET, POST |
| `/api/Ventas/{id}` | GET |
| `/api/salud` | GET, disponibilidad del proceso API |

OpenAPI está disponible en desarrollo en `/openapi/v1.json`. El endpoint de salud verifica que la API responde; no verifica la conexión de base de datos. Las consultas a los recursos sí la utilizan.

Ver ejemplos en [docs/solicitudes.http](docs/solicitudes.http). Las respuestas pueden incluir 400 por datos inválidos, 404 por registro inexistente y 409 por conflicto de negocio o persistencia. El borrado de una marca con repuestos mantiene la respuesta 400 de la versión anterior.

## Migraciones y base existente

Se conserva la migración `20261009195650_Inicial`. La migración `VentasYClientes` agrega Clientes, Ventas, DetallesVenta y una columna de versión a Repuestos. No elimina ni vuelve a crear Marcas o Repuestos. Las migraciones residen en Infrastructure.

`dotnet ef database update` funciona tanto con una base nueva como con la base anterior que ya tiene la migración Inicial aplicada. No borrar la base ni su tabla `__EFMigrationsHistory`. Si aparecen errores de tablas ya existentes, revisar primero el historial y la cadena de conexión.

El script SQL idempotente está en `docs/base-datos.sql`. Es una alternativa de revisión/aplicación, no un paso adicional después de aplicar las migraciones.

## Pruebas

Ejecutar `04-Pruebas.cmd` o:

```bat
dotnet build Repuestos.Tests\Repuestos.Tests.csproj -m:1
dotnet run --project Repuestos.Tests\Repuestos.Tests.csproj --no-build
```

El ejecutable inicia una API de pruebas en el puerto 6180, crea una base SQLite temporal y realiza 41 comprobaciones con los Controllers, servicios y repositorios reales. No usa ni modifica LocalDB. Al terminar elimina la base temporal. No usa `dotnet test` porque es un ejecutable de integración con aserciones propias.

Incluye validación de campos, duplicados, stock insuficiente, reversión de una venta con detalle inválido, total, agrupación de productos, historial, relaciones y POO. SQLite sustituye la generación de rowversion; esta prueba no verifica la migración ni la concurrencia específicas de SQL Server. Es necesario ejecutar la preparación y el recorrido de venta en Windows antes de entregar.

El flujo web también se verificó con un navegador utilizando la API de pruebas y datos temporales. Las capturas incluidas corresponden a esa prueba, no a los datos personales del estudiante.

## Documentación y presentación

- [Requerimientos y diseño, Word](docs/Requerimientos-Darwin-Repuestos.docx)
- [Requerimientos y diseño, PDF](docs/Requerimientos-Darwin-Repuestos.pdf)
- [Diagrama de clases SVG](docs/modelo-clases.svg), con fuente editable `.dot`.
- [Presentación PDF](docs/Presentacion-Darwin-Repuestos.pdf).
- [Presentación editable](https://chatgpt.com/space/page_821666295d688191a7fcd45e156e92a1), disponible para su propietario en ChatGPT; exportarla desde su menú para adjuntarla a la entrega.
- [Guion de exposición](docs/guion-presentacion.md).

## Entrega

Publicar la versión final en `feature/proyecto-final` y entregar el enlace público de esa rama. Consultar [LEEME-PRIMERO.md](LEEME-PRIMERO.md) antes de copiarla al repositorio existente.

## Alcance académico

El comprobante tiene un número interno y no implementa numeración fiscal, impuestos, descuentos, cobros parciales, devoluciones ni anulación. No hay autenticación en esta versión local. Para uso comercial se deben ampliar las reglas y los controles de acceso.
