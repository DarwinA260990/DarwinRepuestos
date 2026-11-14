using Repuestos.API.Models.Dtos;
using Repuestos.API.Models.Entities;
using Repuestos.Application.Contract;
using Repuestos.Domain.Repository;

namespace Repuestos.Application.Services;

public class MarcaService : IMarcaService
{
    private readonly IMarcaRepository _marcas;

    public MarcaService(IMarcaRepository marcas)
    {
        _marcas = marcas;
    }

    public IReadOnlyList<MarcaDto> ObtenerTodas()
        => _marcas.ObtenerTodos().Select(ADto).ToList();

    public MarcaDto ObtenerPorId(int id)
        => ADto(BuscarMarca(id));

    public MarcaDto Crear(CreateMarcaDto dto)
    {
        var marca = new Marca { Nombre = ValidarNombre(dto.Nombre) };

        _marcas.Agregar(marca);

        return ADto(marca);
    }

    public void Actualizar(int id, UpdateMarcaDto dto)
    {
        if (id != dto.Id)
            throw new ArgumentException(
                "El ID de la URL debe coincidir con el ID enviado.");

        var nombre = ValidarNombre(dto.Nombre);
        var marca = BuscarMarca(id);

        marca.Nombre = nombre;
        _marcas.Actualizar(marca);
    }

    public void Eliminar(int id)
    {
        var marca = BuscarMarca(id);

        if (_marcas.TieneRepuestos(id))
            throw new InvalidOperationException(
                "No puedes eliminar una marca que tiene repuestos asociados.");

        _marcas.Eliminar(marca);
    }

    private Marca BuscarMarca(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return _marcas.ObtenerPorId(id)
            ?? throw new KeyNotFoundException("La marca no existe.");
    }

    private static string ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 100)
            throw new ArgumentException(
                "El nombre es obligatorio y debe tener hasta 100 caracteres.");

        return nombre.Trim();
    }

    private static MarcaDto ADto(Marca marca) => new()
    {
        Id = marca.Id,
        Nombre = marca.Nombre
    };
}