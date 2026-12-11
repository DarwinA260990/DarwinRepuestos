using Microsoft.EntityFrameworkCore;
using Repuestos.Infrastructure.Context;
using Repuestos.Domain.Entities;
using Repuestos.Domain.Repository;

namespace Repuestos.Infrastructure.Repositories;

public class MarcaRepository : IMarcaRepository
{
    private readonly DataContext _context;

    public MarcaRepository(DataContext context)
    {
        _context = context;
    }

    public IReadOnlyList<Marca> ObtenerTodos()
        => _context.Marcas.AsNoTracking().ToList();

    public Marca? ObtenerPorId(int id)
        => _context.Marcas.Find(id);

    public bool TieneRepuestos(int id)
        => _context.Repuestos.Any(r => r.MarcaId == id);

    public void Agregar(Marca marca)
    {
        _context.Marcas.Add(marca);
        _context.SaveChanges();
    }

    public void Actualizar(Marca marca)
    {
        _context.Entry(marca).State = EntityState.Modified;
        _context.SaveChanges();
    }

    public void Eliminar(Marca marca)
    {
        _context.Marcas.Remove(marca);
        _context.SaveChanges();
    }
}