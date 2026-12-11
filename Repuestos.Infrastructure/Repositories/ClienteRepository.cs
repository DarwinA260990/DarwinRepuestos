using Microsoft.EntityFrameworkCore;
using Repuestos.Domain.Entities;
using Repuestos.Domain.Repository;
using Repuestos.Infrastructure.Context;
namespace Repuestos.Infrastructure.Repositories;
public class ClienteRepository(DataContext db) : IClienteRepository
{
    public IReadOnlyList<Cliente> ObtenerTodos() => db.Clientes.AsNoTracking().OrderBy(c=>c.Nombre).ToList();
    public Cliente? ObtenerPorId(int id) => db.Clientes.Find(id);
    public bool ExisteDocumento(string documento, int? excluir = null) => db.Clientes.Any(c=> c.Documento == documento && (!excluir.HasValue || c.Id != excluir.Value));
    public bool TieneVentas(int id) => db.Ventas.Any(v=>v.ClienteId==id);
    public void Agregar(Cliente c) { db.Clientes.Add(c); db.SaveChanges(); }
    public void Actualizar(Cliente c) { db.Entry(c).State=EntityState.Modified; db.SaveChanges(); }
    public void Eliminar(Cliente c) { db.Clientes.Remove(c); db.SaveChanges(); }
}
