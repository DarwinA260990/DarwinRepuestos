using Microsoft.AspNetCore.Mvc;
using Repuestos.Application.Dtos;
using Repuestos.Application.Contract;

namespace Repuestos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepuestosController : ControllerBase
{
    private readonly IRepuestoService _repuestos;

    public RepuestosController(IRepuestoService repuestos)
    {
        _repuestos = repuestos;
    }

    [HttpGet]
    public ActionResult<IEnumerable<RepuestoDto>> GetAll()
        => Ok(_repuestos.ObtenerTodos());

    [HttpGet("{id:int}")]
    public ActionResult<RepuestoDto> GetById(int id)
    {
        try
        {
            return Ok(_repuestos.ObtenerPorId(id));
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
    public ActionResult<RepuestoDto> Create(CreateRepuestoDto dto)
    {
        try
        {
            var repuesto = _repuestos.Crear(dto);
            return CreatedAtAction(nameof(GetById), new { id = repuesto.Id }, repuesto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex) when (ex.Message == "Ya existe un repuesto con ese código.")
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateRepuestoDto dto)
    {
        try
        {
            _repuestos.Actualizar(id, dto);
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
        catch (InvalidOperationException ex) when (ex.Message == "Ya existe un repuesto con ese código.")
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            _repuestos.Eliminar(id);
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
}