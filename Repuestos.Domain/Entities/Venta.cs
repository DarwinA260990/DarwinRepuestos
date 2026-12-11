namespace Repuestos.Domain.Entities;
public class Venta
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public string ClienteNombre { get; set; } = "";
    public string ClienteDocumento { get; set; } = "";
    public string ClienteDireccion { get; set; } = "";
    public string ClienteTelefono { get; set; } = "";
    public decimal Total { get; set; }
    public List<DetalleVenta> Detalles { get; set; } = new();
    public Venta() { }
    public Venta(Cliente cliente)
    {
        ClienteId = cliente.Id; ClienteNombre = cliente.Nombre;
        ClienteDocumento = cliente.Documento; ClienteDireccion = cliente.Direccion;
        ClienteTelefono = cliente.Telefono;
    }
    public decimal CalcularTotal() => CalcularTotal(Detalles);
    public decimal CalcularTotal(IEnumerable<DetalleVenta> detalles)
        => detalles.Sum(d => d.Cantidad * d.Precio);
}
