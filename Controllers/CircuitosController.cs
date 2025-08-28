using F1ApiBase.Models;
using F1ApiBase.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace F1ApiBase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CircuitosController : ControllerBase
    {
        private readonly ICircuitoService _circuitoService;
        private readonly IPilotoService _pilotoService;
        public CircuitosController(ICircuitoService circuitoService, IPilotoService pilotoService)
        {
            _circuitoService = circuitoService;
            _pilotoService = pilotoService;
        }
       
        [HttpGet]
        public ActionResult<IEnumerable<Circuito>> Get()
        {
            try
            {
                var circuitos = _circuitoService.GetAllCircuitos();

                if (circuitos == null || !circuitos.Any())
                {
                    return NotFound("No se encontraron circuitos.");
                }

                return Ok(circuitos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Ocurrió un error interno");
            }
        }


        [HttpPost]
        public ActionResult<Circuito> Post([FromBody] Circuito circuito)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Datos inválidos.");
            }
            var newCircuito = _circuitoService.AddCircuito(circuito);
            return CreatedAtAction(nameof(Get), new { id = newCircuito.Id }, newCircuito);
        }
       
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Circuito circuito)
        {
            if (id != circuito.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingCircuito = _circuitoService.GetCircuitoById(id);
            if (existingCircuito == null)
            {
                return NotFound();
            }
            var updated = _circuitoService.UpdateCircuito(circuito);
            if (!updated)
            {
                return StatusCode(500, "Error al actualizar el circuito.");
            }
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var existingCircuito = _circuitoService.GetCircuitoById(id);
            if (existingCircuito == null)
            {
                return NotFound();
            }
            var deleted = _circuitoService.DeleteCircuito(id);
            if (!deleted)
            {
                return StatusCode(500, "Error al eliminar el circuito.");
            }
            return NoContent();
        }

    }
}
