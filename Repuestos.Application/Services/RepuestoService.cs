using Repuestos.API.Models.Dtos;
using Repuestos.API.Models.Entities;
using Repuestos.Application.Contract;
using Repuestos.Domain.Repository;

namespace Repuestos.Application.Services;

public class RepuestoService : IRepuestoService
{
    private readonly IRepuestoRepository _repuestos;
    private readonly IMarcaRepository _marcas;

    public RepuestoService(IRepuestoRepository repuestos, IMarcaRepository marcas)
    {
        _repuestos = repuestos;
        _marcas = marcas;
    }

    public IReadOnlyList<RepuestoDto> ObtenerTodos()
        => _repuestos.ObtenerTodos().Select(ADto).ToList();

    public RepuestoDto ObtenerPorId(int id)
        => ADto(BuscarRepuesto(id));

    public RepuestoDto Crear(CreateRepuestoDto dto)
    {
        ValidarCampos(dto.Codigo, dto.Nombre, dto.Precio, dto.Cantidad);
        var marca = BuscarMarca(dto.MarcaId);
        var codigo = dto.Codigo.Trim();

        if (_repuestos.ExisteCodigo(codigo))
            throw new InvalidOperationException("Ya existe un repuesto con ese código.");

        var repuesto = new Repuesto
        {
            Codigo = codigo,
            Nombre = dto.Nombre.Trim(),
            Precio = dto.Precio,
            Cantidad = dto.Cantidad,
            MarcaId = marca.Id,
            Marca = marca
        };

        _repuestos.Agregar(repuesto);
        return ADto(repuesto);
    }

    public void Actualizar(int id, UpdateRepuestoDto dto)
    {
        if (id != dto.Id)
            throw new ArgumentException("El ID de la URL debe coincidir con el ID enviado.");

        ValidarCampos(dto.Codigo, dto.Nombre, dto.Precio, dto.Cantidad);
        var repuesto = BuscarRepuesto(id);
        var marca = BuscarMarca(dto.MarcaId);
        var codigo = dto.Codigo.Trim();

        if (_repuestos.ExisteCodigo(codigo, id))
            throw new InvalidOperationException("Ya existe un repuesto con ese código.");

        repuesto.Codigo = codigo;
        repuesto.Nombre = dto.Nombre.Trim();
        repuesto.Precio = dto.Precio;
        repuesto.Cantidad = dto.Cantidad;
        repuesto.MarcaId = marca.Id;
        repuesto.Marca = marca;

        _repuestos.Actualizar(repuesto);
    }

    public void Eliminar(int id)
        => _repuestos.Eliminar(BuscarRepuesto(id));

    private Repuesto BuscarRepuesto(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _repuestos.ObtenerPorId(id)
            ?? throw new KeyNotFoundException("El repuesto no existe.");
    }

    private Marca BuscarMarca(int marcaId)
    {
        if (marcaId <= 0)
            throw new ArgumentException("El ID de la marca debe ser mayor que cero.");

        return _marcas.ObtenerPorId(marcaId)
            ?? throw new ArgumentException("La marca indicada no existe.");
    }

    private static void ValidarCampos(
        string? codigo, string? nombre, decimal precio, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(codigo) || codigo.Trim().Length > 50)
            throw new ArgumentException(
                "El código es obligatorio y debe tener hasta 50 caracteres.");

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 150)
            throw new ArgumentException(
                "El nombre es obligatorio y debe tener hasta 150 caracteres.");

        if (precio <= 0 || precio > 9999999999999999.99m
            || decimal.Round(precio, 2) != precio)
            throw new ArgumentException(
                "El precio debe ser positivo, estar dentro del rango permitido y tener hasta dos decimales.");

        if (cantidad < 0)
            throw new ArgumentException("La cantidad no puede ser negativa.");
    }

    private static RepuestoDto ADto(Repuesto repuesto) => new()
    {
        Id = repuesto.Id,
        Codigo = repuesto.Codigo,
        Nombre = repuesto.Nombre,
        Precio = repuesto.Precio,
        Cantidad = repuesto.Cantidad,
        MarcaId = repuesto.MarcaId,
        MarcaNombre = repuesto.Marca.Nombre
    };
}