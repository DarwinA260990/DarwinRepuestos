using Repuestos.Application.Dtos;

namespace Repuestos.Application.Contract;

public interface IRepuestoService
{
    IReadOnlyList<RepuestoDto> ObtenerTodos();
    RepuestoDto ObtenerPorId(int id);
    RepuestoDto Crear(CreateRepuestoDto dto);
    void Actualizar(int id, UpdateRepuestoDto dto);
    void Eliminar(int id);
}