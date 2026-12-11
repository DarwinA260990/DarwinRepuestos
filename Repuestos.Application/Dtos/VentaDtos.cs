namespace Repuestos.Application.Dtos;
public class CreateVentaDto
{
    public int ClienteId { get; set; }
    public List<CreateDetalleVentaDto> Detalles { get; set; } = new();
}
public class CreateDetalleVentaDto
{
    public int RepuestoId { get; set; }
    public int Cantidad { get; set; }
}
public record DetalleVentaDto(int RepuestoId, string Codigo, string Nombre, int Cantidad, decimal Precio, decimal Subtotal);
public record VentaDto(int Id, DateTime Fecha, int ClienteId, string ClienteNombre, string ClienteDocumento,
    string ClienteTelefono, string ClienteDireccion, decimal Total, IReadOnlyList<DetalleVentaDto> Detalles);
