using Microsoft.AspNetCore.Mvc;
using Repuestos.API.Models.Dtos;
using Repuestos.API.Models.Entities;
using Repuestos.Domain.Repository;

namespace Repuestos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepuestosController : ControllerBase
{
    private readonly IRepuestoRepository _repuestos;
    private readonly IMarcaRepository _marcas;

    public RepuestosController(
        IRepuestoRepository repuestos,
        IMarcaRepository marcas)
    {
        _repuestos = repuestos;
        _marcas = marcas;
    }

    [HttpGet]
    public ActionResult<IEnumerable<RepuestoDto>> GetAll()
    {
        return Ok(_repuestos.ObtenerTodos().Select(ADto).ToList());
    }

    [HttpGet("{id:int}")]
    public ActionResult<RepuestoDto> GetById(int id)
    {
        var repuesto = _repuestos.ObtenerPorId(id);

        if (repuesto == null)
            return NotFound("El repuesto no existe.");

        return Ok(ADto(repuesto));
    }

    [HttpPost]
    public ActionResult<RepuestoDto> Create(CreateRepuestoDto dto)
    {
        var error = ValidarCampos(dto.Codigo, dto.Nombre, dto.Precio, dto.Cantidad);
        if (error != null)
            return BadRequest(error);

        var marca = _marcas.ObtenerPorId(dto.MarcaId);
        if (marca == null)
            return BadRequest("La marca indicada no existe.");

        var codigo = dto.Codigo.Trim();
        if (_repuestos.ExisteCodigo(codigo))
            return Conflict("Ya existe un repuesto con ese código.");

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

        return CreatedAtAction(nameof(GetById),
            new { id = repuesto.Id }, ADto(repuesto));
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateRepuestoDto dto)
    {
        if (id != dto.Id)
            return BadRequest("El ID de la URL debe coincidir con el ID enviado.");

        var error = ValidarCampos(dto.Codigo, dto.Nombre, dto.Precio, dto.Cantidad);
        if (error != null)
            return BadRequest(error);

        var repuesto = _repuestos.ObtenerPorId(id);
        if (repuesto == null)
            return NotFound("El repuesto no existe.");

        var marca = _marcas.ObtenerPorId(dto.MarcaId);
        if (marca == null)
            return BadRequest("La marca indicada no existe.");

        var codigo = dto.Codigo.Trim();
        if (_repuestos.ExisteCodigo(codigo, id))
            return Conflict("Ya existe un repuesto con ese código.");

        repuesto.Codigo = codigo;
        repuesto.Nombre = dto.Nombre.Trim();
        repuesto.Precio = dto.Precio;
        repuesto.Cantidad = dto.Cantidad;
        repuesto.MarcaId = marca.Id;
        repuesto.Marca = marca;

        _repuestos.Actualizar(repuesto);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var repuesto = _repuestos.ObtenerPorId(id);
        if (repuesto == null)
            return NotFound("El repuesto no existe.");

        _repuestos.Eliminar(repuesto);

        return NoContent();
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

    private static string? ValidarCampos(
        string? codigo, string? nombre, decimal precio, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(codigo) || codigo.Trim().Length > 50)
            return "El código es obligatorio y debe tener hasta 50 caracteres.";

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 150)
            return "El nombre es obligatorio y debe tener hasta 150 caracteres.";

        if (precio <= 0 || precio > 9999999999999999.99m
            || decimal.Round(precio, 2) != precio)
            return "El precio debe ser positivo, estar dentro del rango permitido y tener hasta dos decimales.";

        if (cantidad < 0)
            return "La cantidad no puede ser negativa.";

        return null;
    }
}