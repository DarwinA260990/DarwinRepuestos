using Microsoft.EntityFrameworkCore;
using Repuestos.Infrastructure.Context;
using Repuestos.Domain.Entities;
using Repuestos.Domain.Repository;

namespace Repuestos.Infrastructure.Repositories;

public class RepuestoRepository : IRepuestoRepository
{
    private readonly DataContext _context;

    public RepuestoRepository(DataContext context)
    {
        _context = context;
    }

    public IReadOnlyList<Repuesto> ObtenerTodos()
        => _context.Repuestos.AsNoTracking()
            .Include(r => r.Marca)
            .ToList();

    public Repuesto? ObtenerPorId(int id)
        => _context.Repuestos.Include(r => r.Marca)
            .FirstOrDefault(r => r.Id == id);

    public bool ExisteCodigo(string codigo, int? idExcluir = null)
        => _context.Repuestos.Any(r =>
            r.Codigo == codigo &&
            (!idExcluir.HasValue || r.Id != idExcluir.Value));

    public void Agregar(Repuesto repuesto)
    {
        _context.Repuestos.Add(repuesto);
        _context.SaveChanges();
    }

    public void Actualizar(Repuesto repuesto)
    {
        _context.Entry(repuesto).State = EntityState.Modified;
        _context.SaveChanges();
    }

    public void Eliminar(Repuesto repuesto)
    {
        if (_context.DetallesVenta.Any(d => d.RepuestoId == repuesto.Id))
            throw new InvalidOperationException("No puedes eliminar un repuesto con ventas registradas.");
        _context.Repuestos.Remove(repuesto);
        _context.SaveChanges();
    }
}
