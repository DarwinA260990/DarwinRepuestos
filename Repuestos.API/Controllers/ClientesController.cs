using Microsoft.AspNetCore.Mvc;
using Repuestos.Application.Contract;
using Repuestos.Application.Dtos;
namespace Repuestos.API.Controllers;
[ApiController, Route("api/[controller]")]
public class ClientesController(IClienteService clientes):ControllerBase
{
    [HttpGet] public IActionResult GetAll()=>Ok(clientes.ObtenerTodos());
    [HttpGet("{id:int}")] public IActionResult GetById(int id)=>Ok(clientes.ObtenerPorId(id));
    [HttpPost] public IActionResult Create(CreateClienteDto dto)
    {var c=clientes.Crear(dto);return CreatedAtAction(nameof(GetById),new{id=c.Id},c);}
    [HttpPut("{id:int}")] public IActionResult Update(int id,UpdateClienteDto dto)
    {clientes.Actualizar(id,dto);return NoContent();}
    [HttpDelete("{id:int}")] public IActionResult Delete(int id)
    {clientes.Eliminar(id);return NoContent();}
}
