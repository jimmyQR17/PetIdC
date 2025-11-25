using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;

namespace PetId.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DuenoController : ControllerBase
    {
        private readonly IDuenoRepository _duenoRepository;

        public DuenoController(IDuenoRepository duenoRepository)
        {
            _duenoRepository = duenoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _duenoRepository.ListarAsync();
            return Ok(lista);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id)
        {
            var dueno = await _duenoRepository.ObtenerPorIdAsync(id);
            if (dueno == null)
                return NotFound();

            return Ok(dueno);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DuenoGuardarRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuario = User.Identity?.Name ?? "SYSTEM"; // luego lo mejoramos

            var id = await _duenoRepository.GuardarAsync(request, usuario);
            var creado = await _duenoRepository.ObtenerPorIdAsync(id);

            return CreatedAtAction(nameof(GetById), new { id }, creado);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] DuenoGuardarRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            request.IdDueno = id;

            var usuario = User.Identity?.Name ?? "SYSTEM";

            await _duenoRepository.GuardarAsync(request, usuario);

            var actualizado = await _duenoRepository.ObtenerPorIdAsync(id);
            return Ok(actualizado);
        }

        [HttpPatch("{id:long}/estado")]
        public async Task<IActionResult> CambiarEstado(long id, [FromBody] DuenoCambiarEstadoRequestDto request)
        {
            var usuario = User.Identity?.Name ?? "SYSTEM";

            await _duenoRepository.CambiarEstadoAsync(id, request.CodigoEstado, usuario);

            var dueno = await _duenoRepository.ObtenerPorIdAsync(id);
            return Ok(dueno);
        }
    }
}
