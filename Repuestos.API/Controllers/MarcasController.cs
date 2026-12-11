using Microsoft.AspNetCore.Mvc;
using Repuestos.Application.Dtos;
using Repuestos.Application.Contract;

namespace Repuestos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarcasController : ControllerBase
{
    private readonly IMarcaService _marcas;

    public MarcasController(IMarcaService marcas)
    {
        _marcas = marcas;
    }

    [HttpGet]
    public ActionResult<IEnumerable<MarcaDto>> GetAll()
    {
        return Ok(_marcas.ObtenerTodas());
    }

    [HttpGet("{id:int}")]
    public ActionResult<MarcaDto> GetById(int id)
    {
        try
        {
            return Ok(_marcas.ObtenerPorId(id));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public ActionResult<MarcaDto> Create(CreateMarcaDto dto)
    {
        try
        {
            var marca = _marcas.Crear(dto);
            return CreatedAtAction(nameof(GetById), new { id = marca.Id }, marca);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateMarcaDto dto)
    {
        try
        {
            _marcas.Actualizar(id, dto);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            _marcas.Eliminar(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}