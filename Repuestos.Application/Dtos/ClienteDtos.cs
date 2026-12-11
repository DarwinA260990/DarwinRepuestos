namespace Repuestos.Application.Dtos;
public class ClienteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Documento { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Direccion { get; set; } = "";
}
public class CreateClienteDto
{
    public string Nombre { get; set; } = "";
    public string Documento { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Direccion { get; set; } = "";
}
public class UpdateClienteDto : CreateClienteDto { public int Id { get; set; } }
