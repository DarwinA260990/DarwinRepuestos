namespace Repuestos.Domain.Core;
public abstract class Persona
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Documento { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Direccion { get; set; } = "";
    protected Persona() { }
    protected Persona(string nombre, string documento, string telefono, string direccion)
        => (Nombre, Documento, Telefono, Direccion) = (nombre, documento, telefono, direccion);
    public abstract string ObtenerIdentificacion();
}
