using System.Data;
using Microsoft.EntityFrameworkCore;
using Repuestos.Domain.Entities;
using Repuestos.Domain.Repository;
using Repuestos.Infrastructure.Context;
namespace Repuestos.Infrastructure.Repositories;
public class VentaRepository(DataContext db) : IVentaRepository
{
    public IReadOnlyList<Venta> ObtenerTodas() => db.Ventas.AsNoTracking().Include(v=>v.Detalles).OrderByDescending(v=>v.Id).ToList();
    public Venta? ObtenerPorId(int id) => db.Ventas.AsNoTracking().Include(v=>v.Detalles).FirstOrDefault(v=>v.Id==id);
    public Venta Registrar(int clienteId, IReadOnlyDictionary<int,int> cantidades)
    {
        using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var cliente = db.Clientes.Find(clienteId) ?? throw new ArgumentException("El cliente no existe.");
        var venta = new Venta(cliente);
        foreach(var linea in cantidades.OrderBy(l=>l.Key))
        {
            var repuesto = db.Repuestos.Find(linea.Key) ?? throw new ArgumentException($"El repuesto {linea.Key} no existe.");
            if(linea.Value <= 0 || repuesto.Cantidad < linea.Value)
                throw new InvalidOperationException($"Existencias insuficientes para {repuesto.Nombre}.");
            repuesto.Cantidad -= linea.Value;
            venta.Detalles.Add(new DetalleVenta(repuesto,linea.Value));
        }
        venta.Total=venta.CalcularTotal();
        if(venta.Total > 9999999999999999.99m) throw new ArgumentException("El total supera el límite permitido.");
        db.Ventas.Add(venta);
        db.SaveChanges();
        tx.Commit();
        return venta;
    }
}
