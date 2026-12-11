using Repuestos.Domain.Core;
namespace Repuestos.Domain.Entities;
public class Cliente : Persona
{
    public Cliente() { }
    public Cliente(string nombre, string documento, string telefono, string direccion)
        : base(nombre, documento, telefono, direccion) { }
    public override string ObtenerIdentificacion() => $"{Nombre} ({Documento})";
}
