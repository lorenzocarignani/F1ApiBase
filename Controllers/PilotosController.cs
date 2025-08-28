using Microsoft.AspNetCore.Mvc;
using F1ApiBase.Models;
using F1ApiBase.Services.Interfaces;

namespace F1ApiBase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PilotosController : ControllerBase
    {
        private readonly IPilotoService _pilotoService;

        public PilotosController(IPilotoService pilotoService)
        {
            _pilotoService = pilotoService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            // TODO: Implementar obtención de todos los pilotos
            var pilotos = _pilotoService.GetAllPilotos();
            return Ok(pilotos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            // TODO: Implementar obtención por ID
            var piloto = _pilotoService.GetPilotoById(id);

            if (piloto == null)
                return NotFound();

            return Ok(piloto);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Piloto piloto)
        {
            // TODO: Implementar creación
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = _pilotoService.AddPiloto(piloto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Piloto piloto)
        {
            // TODO: Implementar actualización
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != piloto.Id)
                return BadRequest("ID mismatch");

            var updated = _pilotoService.UpdatePiloto(piloto);

            if (!updated)
                return NotFound();

            return Ok(piloto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // TODO: Implementar eliminación
            var result = _pilotoService.DeletePiloto(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
