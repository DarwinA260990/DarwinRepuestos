using Repuestos.Application.Dtos;

namespace Repuestos.Application.Contract;

public interface IMarcaService
{
    IReadOnlyList<MarcaDto> ObtenerTodas();
    MarcaDto ObtenerPorId(int id);
    MarcaDto Crear(CreateMarcaDto dto);
    void Actualizar(int id, UpdateMarcaDto dto);
    void Eliminar(int id);
}