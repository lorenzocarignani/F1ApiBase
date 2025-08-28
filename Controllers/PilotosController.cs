using Microsoft.AspNetCore.Mvc;
using F1ApiBase.Models;
using F1ApiBase.Services.Interfaces;

namespace F1ApiBase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PilotosController : ControllerBase
    {
       
        private readonly IPilotoService _pilotoService;
        public PilotosController(IPilotoService pilotoService)
        {
            _pilotoService = pilotoService;
        }
        [HttpGet] 
        public ActionResult<IEnumerable<Piloto>> Get()
        {
            var pilotos = _pilotoService.GetAllPilotos();
            return Ok(pilotos);
        }

        
        [HttpPost]
        public ActionResult<Piloto> Post([FromBody] Piloto piloto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newPiloto = _pilotoService.AddPiloto(piloto);
            return CreatedAtAction(nameof(Get), new { id = newPiloto.Id }, newPiloto);
        }


       
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Piloto piloto)
        {
            if (id != piloto.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingPiloto = _pilotoService.GetPilotoById(id);
            if (existingPiloto == null)
            {
                return NotFound();
            }
            var updated = _pilotoService.UpdatePiloto(piloto);
            if (!updated)
            {
                return StatusCode(500, "error al actualizar el piloto.");
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var existingPiloto = _pilotoService.GetPilotoById(id);
            if (existingPiloto == null)
            {
                return NotFound();
            }
            var deleted = _pilotoService.DeletePiloto(id);
            if (!deleted)
            {
                return StatusCode(500, "error al borrar el piloto");
            }
            return NoContent();
        }


        // Leer atentamente antes de empezar.
        // Los servicios de la API ya estan hechos, leerlos atentamente y prestarles atencions para llamarlos en los casos que se necesite.
        // Aplicar Dependency inyection y manejo de errores
    }
}
