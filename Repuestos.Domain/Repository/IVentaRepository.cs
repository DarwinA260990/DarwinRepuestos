using Repuestos.Domain.Entities;
namespace Repuestos.Domain.Repository;
public interface IVentaRepository
{
    IReadOnlyList<Venta> ObtenerTodas();
    Venta? ObtenerPorId(int id);
    Venta Registrar(int clienteId, IReadOnlyDictionary<int, int> cantidades);
}
