namespace Repuestos.Domain.Entities;
public class DetalleVenta
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public Venta Venta { get; set; } = null!;
    public int RepuestoId { get; set; }
    public Repuesto Repuesto { get; set; } = null!;
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
    public DetalleVenta() { }
    public DetalleVenta(Repuesto repuesto, int cantidad)
    {
        RepuestoId = repuesto.Id; Codigo = repuesto.Codigo; Nombre = repuesto.Nombre;
        Cantidad = cantidad; Precio = repuesto.Precio;
    }
}
