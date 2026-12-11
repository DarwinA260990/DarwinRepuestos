using Repuestos.Application.Dtos;
namespace Repuestos.Application.Contract;
public interface IVentaService
{
    IReadOnlyList<VentaDto> ObtenerTodas();
    VentaDto ObtenerPorId(int id);
    VentaDto Crear(CreateVentaDto dto);
}
