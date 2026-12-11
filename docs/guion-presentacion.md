# Guion de exposición de Darwin Repuestos

Duración orientativa: 7 a 10 minutos. Presentación editable: https://chatgpt.com/space/page_821666295d688191a7fcd45e156e92a1

1. **Introducción.** Explicar que el proyecto administra una tienda de repuestos y relaciona inventario, clientes y ventas.
2. **Necesidad y alcance.** Mostrar las funciones de cada módulo. Aclarar que el comprobante es académico, sin facturación fiscal ni impuestos.
3. **Arquitectura.** Mostrar las ventanas de API y Web. Explicar que el navegador llama Controllers mediante HTTP/JSON y que los servicios utilizan repositorios para acceder al contexto SQL Server.
4. **Modelo.** Abrir el diagrama de clases. Explicar que DetalleVenta conecta una venta con sus productos y conserva el precio original.
5. **Transacción.** Explicar que factura y stock se guardan juntos. Si una línea no tiene existencias o el producto no existe, no se confirma nada.
6. **POO.** Abrir Persona y Cliente: método abstracto y override. Abrir Venta: constructor que recibe un cliente y dos sobrecargas de CalcularTotal. Mostrar los contratos de servicios/repositorios.
7. **Pruebas.** Ejecutar 04-Pruebas.cmd o mostrar su resultado. Explicar que usa una base temporal separada de los datos de la tienda. La prueba local con SQL Server se muestra en la demostración.
8. **Demostración.** Crear una marca, un repuesto con 10 unidades y un cliente. Vender 2 unidades, revisar que quedan 8 y abrir el comprobante. Intentar borrar el repuesto vendido y mostrar el bloqueo. Terminar mostrando la rama final de GitHub.

Antes de exponer: ejecutar 01-Preparar.cmd, iniciar API y Web, comprobar la conexión y preparar datos de demostración sin información personal real.
