using Microsoft.EntityFrameworkCore;
namespace Repuestos.API.Middleware;
public class ErroresMiddleware(RequestDelegate next, ILogger<ErroresMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch(Exception ex)
        {
            var (estado,mensaje)= ex switch {
                ArgumentException => (400,ex.Message),
                KeyNotFoundException => (404,ex.Message),
                InvalidOperationException => (409,ex.Message),
                DbUpdateConcurrencyException => (409,"Los datos cambiaron. Recarga y vuelve a intentar."),
                DbUpdateException => (409,"No se pudo guardar: revisa duplicados o registros relacionados."),
                _ => (500,"Ocurrió un error interno. Revisa el registro del servidor.") };
            if(estado==500) logger.LogError(ex,"Error en la API");
            context.Response.StatusCode=estado;
            await context.Response.WriteAsJsonAsync(new { mensaje });
        }
    }
}
