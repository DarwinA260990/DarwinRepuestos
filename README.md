# Gestor de Ventas para Tienda de Repuestos

Aplicación web para administrar el inventario, los clientes y las ventas de una tienda de repuestos. Permite organizar productos por marca, consultar precios y existencias, registrar ventas y generar comprobantes imprimibles.

Proyecto final académico desarrollado para aplicar arquitectura en capas, persistencia de datos y programación orientada a objetos.

## Vista del sistema

![Panel principal de Darwin Repuestos](docs/capturas/resumen.png)

## Tecnologías utilizadas

- **Backend:** ASP.NET Core Web API con Controllers y .NET 10.
- **Acceso a datos:** Entity Framework Core con migraciones.
- **Base de datos:** Microsoft SQL Server LocalDB.
- **Frontend:** HTML, CSS y JavaScript puro (Vanilla JS).
- **Control de versiones:** Git y GitHub.

## Objetivo del proyecto

Facilitar el registro de ventas y el control de inventario de una tienda de repuestos, manteniendo relacionados los productos, sus marcas, los clientes y los detalles de cada operación.

## Requisitos funcionales

| Código | Requisito |
|---|---|
| RF-01 | Registrar, consultar, actualizar y eliminar marcas que no tengan repuestos asociados. |
| RF-02 | Administrar repuestos con código único, nombre, precio, cantidad disponible y marca. |
| RF-03 | Registrar, consultar, actualizar y eliminar clientes que no tengan ventas asociadas. |
| RF-04 | Buscar repuestos por código, nombre o marca, y clientes por nombre o documento. |
| RF-05 | Registrar ventas seleccionando un cliente y uno o varios repuestos. |
| RF-06 | Validar las existencias y descontar automáticamente las unidades vendidas. |
| RF-07 | Calcular subtotales y total utilizando los precios almacenados en la base de datos. |
| RF-08 | Consultar e imprimir comprobantes de venta con los datos originales de la operación. |
| RF-09 | Mostrar indicadores de ventas, importe vendido, clientes e inventario. |
| RF-10 | Identificar repuestos con cinco unidades o menos para facilitar su reposición. |

## Requisitos no funcionales

- **Separación de responsabilidades:** organización del código en capas de dominio, aplicación, infraestructura, API y frontend.
- **Integridad de datos:** relaciones mediante claves foráneas y restricciones para proteger registros asociados.
- **Consistencia de ventas:** registro de la venta y actualización del inventario dentro de una transacción.
- **Validación:** comprobación de campos obligatorios, límites de longitud, precios, cantidades y registros duplicados.
- **Usabilidad:** interfaz adaptable a diferentes tamaños de pantalla y mensajes de éxito o error.

## Arquitectura y estructura

| Proyecto | Responsabilidad |
|---|---|
| `Repuestos.Domain` | Entidades, clase abstracta Persona e interfaces de repositorios. |
| `Repuestos.Application` | DTOs, contratos de servicios y validaciones de negocio. |
| `Repuestos.Infrastructure` | Contexto de Entity Framework Core, repositorios y migraciones. |
| `Repuestos.API` | Controllers, endpoints HTTP, configuración de conexión y registro de dependencias. |
| `Repuestos.Web` | Interfaz de usuario con HTML, CSS y JavaScript puro. |
| `Repuestos.Tests` | Pruebas de integración con una base temporal. |
| `docs` | Requerimientos, diagrama de clases, presentación, capturas y ejemplos de solicitudes. |

### Arquitectura distribuida

El frontend y la API se ejecutan como aplicaciones independientes:

- **Frontend:** `http://localhost:5500`
- **API:** `https://localhost:7123`
- **Persistencia:** SQL Server LocalDB, accesible desde el backend.

El navegador consume la API mediante solicitudes HTTP y respuestas JSON. La API utiliza servicios y repositorios para acceder a la base de datos.

Durante la demostración, los componentes se ejecutan en el mismo equipo. Su ejecución en equipos diferentes requiere configurar las direcciones, CORS y una instancia de SQL Server accesible por red.

## Modelo de datos

Las entidades principales son:

- **Marca:** identifica al fabricante de los repuestos.
- **Repuesto:** almacena código, nombre, precio, existencias y marca.
- **Cliente:** contiene los datos de identificación y contacto.
- **Venta:** registra fecha, cliente, total y datos históricos del comprador.
- **DetalleVenta:** identifica los productos vendidos, sus cantidades y precios originales.

![Diagrama de clases](docs/modelo-clases.png)

## Aplicación de conceptos de POO

| Concepto | Implementación |
|---|---|
| Clases normales | Marca, Repuesto, Cliente, Venta y DetalleVenta. |
| Constructores | Cliente inicializa sus datos; Venta y DetalleVenta capturan los datos de la operación. |
| Clase abstracta | Persona reúne los atributos comunes de identificación y contacto. |
| Método abstracto | Persona declara `ObtenerIdentificacion()`. |
| Herencia | Cliente hereda de Persona. |
| Polimorfismo | Cliente implementa `ObtenerIdentificacion()` mediante `override`. |
| Sobrecarga | Venta incluye `CalcularTotal()` y `CalcularTotal(detalles)`. |
| Interfaces | Los contratos de servicios y repositorios permiten separar sus definiciones de sus implementaciones. |

## Requisitos de ejecución

- Windows con SDK .NET 10.
- SQL Server Express LocalDB con la instancia `MSSQLLocalDB`.
- Navegador actualizado.
- Conexión a Internet para restaurar los paquetes NuGet.

Se puede abrir la solución `Repuestos.slnx` en Visual Studio 2026.

## Instalación y ejecución local

### 1. Obtener el proyecto

```bat
git clone --branch feature/proyecto-final https://github.com/DarwinA260990/DarwinRepuestos.git
cd DarwinRepuestos
```

### 2. Configurar la conexión

Revisar `ConnectionStrings:DefaultConnection` en:

```text
Repuestos.API/appsettings.json
```

La configuración incluida utiliza SQL Server LocalDB y autenticación de Windows.

### 3. Preparar el proyecto y la base de datos

Ejecutar desde la raíz:

```bat
01-Preparar.cmd
```

El archivo restaura las herramientas, compila la solución, configura el certificado HTTPS de desarrollo y aplica las migraciones.

Si Windows bloquea `dotnet-tools.json` después de descargar un ZIP, abrir las propiedades de ese archivo y marcar **Desbloquear**.

### 4. Iniciar la API

```bat
02-Iniciar-API.cmd
```

Mantener abierta esa ventana. Se puede comprobar que la API responde en:

```text
https://localhost:7123/api/salud
```

### 5. Iniciar el frontend

En otra ventana:

```bat
03-Iniciar-Web.cmd
```

Abrir:

```text
http://localhost:5500
```

Mantener abiertas ambas ventanas mientras se utiliza el sistema. Para detener los servidores, pulsar `Ctrl+C` en cada una.

## Ejemplo de uso

1. Registrar una marca.
2. Crear un repuesto con precio y diez unidades disponibles.
3. Registrar un cliente.
4. Crear una venta de dos unidades.
5. Consultar la factura generada.
6. Comprobar que el inventario ahora muestra ocho unidades.

El sistema impide eliminar un repuesto que ya aparece en una venta.

## Reglas de negocio

- El código del repuesto y el documento del cliente deben ser únicos.
- Los precios deben ser positivos y tener hasta dos decimales.
- Las existencias no pueden ser negativas.
- Una venta requiere un cliente existente y cantidades positivas.
- No se permite vender una cantidad superior al inventario disponible.
- El servidor determina los precios y el total.
- Si falla una línea, la venta completa se revierte.
- Las facturas conservan los precios y datos del cliente originales.
- Las ventas registradas se consultan sin edición ni eliminación.

## Pruebas

Ejecutar:

```bat
04-Pruebas.cmd
```

El proyecto incluye 41 comprobaciones de integración sobre rutas HTTP, validaciones, duplicados, existencias, transacciones, conservación del historial y conceptos de POO.

Las pruebas usan una base SQLite temporal y no modifican LocalDB. La configuración de pruebas sustituye la generación de `rowversion`, por lo que no verifica la concurrencia específica de SQL Server.

## Documentación

- [Documento de requerimientos — PDF](docs/Requerimientos-Darwin-Repuestos.pdf)
- [Documento de requerimientos — Word](docs/Requerimientos-Darwin-Repuestos.docx)
- [Presentación del proyecto](docs/Presentacion-Darwin-Repuestos.pdf)
- [Guion de exposición](docs/guion-presentacion.md)
- [Diagrama de clases](docs/modelo-clases.svg)
- [Script SQL idempotente](docs/base-datos.sql)
- [Ejemplos de solicitudes HTTP](docs/solicitudes.http)

## Alcance académico

Los comprobantes utilizan numeración interna. Esta versión no incluye facturación fiscal, impuestos, descuentos, devoluciones, anulación de ventas ni autenticación de usuarios.

## Autor

**Darwin Alexander De Gracia**  
**Matrícula:** 2024-1733  
**Institución:** Instituto Tecnológico de Las Américas (ITLA)  
**GitHub:** [@DarwinA260990](https://github.com/DarwinA260990)
