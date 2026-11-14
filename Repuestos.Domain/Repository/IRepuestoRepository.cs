using Repuestos.API.Models.Entities;

namespace Repuestos.Domain.Repository;

public interface IRepuestoRepository
{
    IReadOnlyList<Repuesto> ObtenerTodos();
    Repuesto? ObtenerPorId(int id);
    bool ExisteCodigo(string codigo, int? idExcluir = null);
    void Agregar(Repuesto repuesto);
    void Actualizar(Repuesto repuesto);
    void Eliminar(Repuesto repuesto);
}