using Repuestos.Application.Contract;
using Repuestos.Application.Dtos;
using Repuestos.Domain.Entities;
using Repuestos.Domain.Repository;
namespace Repuestos.Application.Services;
public class VentaService(IVentaRepository ventas) : IVentaService
{
    public IReadOnlyList<VentaDto> ObtenerTodas()=>ventas.ObtenerTodas().Select(ADto).ToList();
    public VentaDto ObtenerPorId(int id)
    {
        if(id<=0) throw new ArgumentException("El ID debe ser positivo.");
        return ADto(ventas.ObtenerPorId(id)??throw new KeyNotFoundException("La venta no existe."));
    }
    public VentaDto Crear(CreateVentaDto dto)
    {
        if(dto.ClienteId<=0) throw new ArgumentException("Selecciona un cliente válido.");
        if(dto.Detalles is null || dto.Detalles.Count==0 || dto.Detalles.Count>100) throw new ArgumentException("La venta requiere entre 1 y 100 líneas.");
        if(dto.Detalles.Any(d=>d is null || d.RepuestoId<=0 || d.Cantidad<=0)) throw new ArgumentException("Repuesto y cantidad deben ser positivos.");
        var cantidades=new Dictionary<int,int>();
        foreach(var d in dto.Detalles)
        {
            long cantidad=(long)cantidades.GetValueOrDefault(d.RepuestoId)+d.Cantidad;
            if(cantidad>int.MaxValue) throw new ArgumentException("Cantidad fuera de rango.");
            cantidades[d.RepuestoId]=(int)cantidad;
        }
        return ADto(ventas.Registrar(dto.ClienteId,cantidades));
    }
    private static VentaDto ADto(Venta v)=>new(v.Id,v.Fecha,v.ClienteId,v.ClienteNombre,v.ClienteDocumento,
        v.ClienteTelefono,v.ClienteDireccion,v.Total,v.Detalles.Select(d=>new DetalleVentaDto(d.RepuestoId,d.Codigo,d.Nombre,d.Cantidad,d.Precio,d.Cantidad*d.Precio)).ToList());
}
