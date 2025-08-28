using Microsoft.AspNetCore.Mvc;
using F1ApiBase.Models;
using F1ApiBase.Services.Interfaces;

namespace F1ApiBase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CircuitosController : ControllerBase
    {
        private readonly ICircuitoService _circuitoService;

        public CircuitosController(ICircuitoService circuitoService)
        {
            _circuitoService = circuitoService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            // TODO: Implementar obtención de todos los circuitos
            var circuitos = _circuitoService.GetAllCircuitos();
            return Ok(circuitos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            // TODO: Implementar obtención por ID
            var circuito = _circuitoService.GetCircuitoById(id);

            if (circuito == null)
                return NotFound();

            return Ok(circuito);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Circuito circuito)
        {
            // TODO: Implementar creación
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = _circuitoService.AddCircuito(circuito);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Circuito circuito)
        {
            // TODO: Implementar actualización
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != circuito.Id)
                return BadRequest("ID mismatch");

            var updated = _circuitoService.UpdateCircuito(circuito);

            if (!updated)
                return NotFound();

            return Ok(circuito);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // TODO: Implementar eliminación
            var result = _circuitoService.DeleteCircuito(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
