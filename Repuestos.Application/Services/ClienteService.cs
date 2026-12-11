using System.Text.RegularExpressions;
using Repuestos.Application.Contract;
using Repuestos.Application.Dtos;
using Repuestos.Domain.Entities;
using Repuestos.Domain.Repository;
namespace Repuestos.Application.Services;
public class ClienteService(IClienteRepository clientes) : IClienteService
{
    public IReadOnlyList<ClienteDto> ObtenerTodos()=>clientes.ObtenerTodos().Select(ADto).ToList();
    public ClienteDto ObtenerPorId(int id)=>ADto(Buscar(id));
    public ClienteDto Crear(CreateClienteDto dto)
    {
        Validar(dto);
        if(clientes.ExisteDocumento(dto.Documento.Trim())) throw new InvalidOperationException("Ya existe un cliente con ese documento.");
        var c=new Cliente(dto.Nombre.Trim(),dto.Documento.Trim(),dto.Telefono.Trim(),dto.Direccion.Trim());
        clientes.Agregar(c); return ADto(c);
    }
    public void Actualizar(int id, UpdateClienteDto dto)
    {
        if(id!=dto.Id) throw new ArgumentException("Los IDs deben coincidir.");
        Validar(dto); var c=Buscar(id);
        if(clientes.ExisteDocumento(dto.Documento.Trim(),id)) throw new InvalidOperationException("Ya existe un cliente con ese documento.");
        c.Nombre=dto.Nombre.Trim();c.Documento=dto.Documento.Trim();c.Telefono=dto.Telefono.Trim();c.Direccion=dto.Direccion.Trim();
        clientes.Actualizar(c);
    }
    public void Eliminar(int id)
    {
        var c=Buscar(id);
        if(clientes.TieneVentas(id)) throw new InvalidOperationException("El cliente tiene ventas y no puede eliminarse.");
        clientes.Eliminar(c);
    }
    private Cliente Buscar(int id)
    {
        if(id<=0) throw new ArgumentException("El ID debe ser positivo.");
        return clientes.ObtenerPorId(id)??throw new KeyNotFoundException("El cliente no existe.");
    }
    private static void Validar(CreateClienteDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.Nombre)||dto.Nombre.Trim().Length>100) throw new ArgumentException("Nombre obligatorio: máximo 100 caracteres.");
        if(string.IsNullOrWhiteSpace(dto.Documento)||dto.Documento.Trim().Length>30) throw new ArgumentException("Documento obligatorio: máximo 30 caracteres.");
        if(string.IsNullOrWhiteSpace(dto.Telefono)||dto.Telefono.Length>25||!Regex.IsMatch(dto.Telefono,@"^[0-9+() .-]+$")||dto.Telefono.Count(char.IsDigit)<7) throw new ArgumentException("Teléfono inválido: de 7 a 25 caracteres, con números y separadores.");
        if(string.IsNullOrWhiteSpace(dto.Direccion)||dto.Direccion.Trim().Length>250) throw new ArgumentException("Dirección obligatoria: máximo 250 caracteres.");
    }
    private static ClienteDto ADto(Cliente c)=>new(){Id=c.Id,Nombre=c.Nombre,Documento=c.Documento,Telefono=c.Telefono,Direccion=c.Direccion};
}
