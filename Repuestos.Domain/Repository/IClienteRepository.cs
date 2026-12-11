using Repuestos.Domain.Entities;
namespace Repuestos.Domain.Repository;
public interface IClienteRepository
{
    IReadOnlyList<Cliente> ObtenerTodos();
    Cliente? ObtenerPorId(int id);
    bool ExisteDocumento(string documento, int? excluir = null);
    bool TieneVentas(int id);
    void Agregar(Cliente cliente);
    void Actualizar(Cliente cliente);
    void Eliminar(Cliente cliente);
}
