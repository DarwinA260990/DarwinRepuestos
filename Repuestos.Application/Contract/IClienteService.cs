using Repuestos.Application.Dtos;
namespace Repuestos.Application.Contract;
public interface IClienteService
{
    IReadOnlyList<ClienteDto> ObtenerTodos();
    ClienteDto ObtenerPorId(int id);
    ClienteDto Crear(CreateClienteDto dto);
    void Actualizar(int id, UpdateClienteDto dto);
    void Eliminar(int id);
}
