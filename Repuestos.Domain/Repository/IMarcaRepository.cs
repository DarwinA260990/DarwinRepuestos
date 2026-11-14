using Repuestos.API.Models.Entities;

namespace Repuestos.Domain.Repository;

public interface IMarcaRepository
{
    IReadOnlyList<Marca> ObtenerTodos();
    Marca? ObtenerPorId(int id);
    bool TieneRepuestos(int id);
    void Agregar(Marca marca);
    void Actualizar(Marca marca);
    void Eliminar(Marca marca);
}