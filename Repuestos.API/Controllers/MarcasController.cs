using Microsoft.AspNetCore.Mvc;
using Repuestos.API.Models.Dtos;
using Repuestos.API.Models.Entities;
using Repuestos.Domain.Repository;

namespace Repuestos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarcasController : ControllerBase
    {
        private readonly IMarcaRepository _marcas;

        public MarcasController(IMarcaRepository marcas)
        {
            _marcas = marcas;
        }

        // GET: api/Marcas
        [HttpGet]
        public ActionResult<IEnumerable<MarcaDto>> GetAll()
        {
            var marcas = _marcas.ObtenerTodos()
                .Select(m => new MarcaDto
                {
                    Id = m.Id,
                    Nombre = m.Nombre
                })
                .ToList();

            return Ok(marcas);
        }

        // GET: api/Marcas/1
        [HttpGet("{id:int}")]
        public ActionResult<MarcaDto> GetById(int id)
        {
            var marca = _marcas.ObtenerPorId(id);

            if (marca == null)
            {
                return NotFound("La marca no existe.");
            }

            var resultado = new MarcaDto
            {
                Id = marca.Id,
                Nombre = marca.Nombre
            };

            return Ok(resultado);
        }

        // POST: api/Marcas
        [HttpPost]
        public ActionResult<MarcaDto> Create(CreateMarcaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre)
                || dto.Nombre.Trim().Length > 100)
            {
                return BadRequest(
                    "El nombre es obligatorio y debe tener hasta 100 caracteres.");
            }

            var marca = new Marca
            {
                Nombre = dto.Nombre.Trim()
            };

            _marcas.Agregar(marca);

            var resultado = new MarcaDto
            {
                Id = marca.Id,
                Nombre = marca.Nombre
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = marca.Id },
                resultado);
        }

        // PUT: api/Marcas/1
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdateMarcaDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(
                    "El ID de la URL debe coincidir con el ID enviado.");
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre)
                || dto.Nombre.Trim().Length > 100)
            {
                return BadRequest(
                    "El nombre es obligatorio y debe tener hasta 100 caracteres.");
            }

            var marca = _marcas.ObtenerPorId(id);

            if (marca == null)
            {
                return NotFound("La marca no existe.");
            }

            marca.Nombre = dto.Nombre.Trim();
            _marcas.Actualizar(marca);

            return NoContent();
        }

        // DELETE: api/Marcas/1
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var marca = _marcas.ObtenerPorId(id);

            if (marca == null)
            {
                return NotFound("La marca no existe.");
            }

            if (_marcas.TieneRepuestos(id))
            {
                return BadRequest(
                    "No puedes eliminar una marca que tiene repuestos asociados.");
            }

            _marcas.Eliminar(marca);

            return NoContent();
        }
    }
}