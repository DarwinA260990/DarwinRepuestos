using Microsoft.AspNetCore.Mvc;
using Repuestos.Application.Contract;
using Repuestos.Application.Dtos;
namespace Repuestos.API.Controllers;
[ApiController, Route("api/[controller]")]
public class VentasController(IVentaService ventas):ControllerBase
{
    [HttpGet] public IActionResult GetAll()=>Ok(ventas.ObtenerTodas());
    [HttpGet("{id:int}")] public IActionResult GetById(int id)=>Ok(ventas.ObtenerPorId(id));
    [HttpPost] public IActionResult Create(CreateVentaDto dto)
    {var v=ventas.Crear(dto);return CreatedAtAction(nameof(GetById),new{id=v.Id},v);}
}
