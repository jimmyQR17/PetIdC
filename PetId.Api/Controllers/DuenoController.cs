using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;
using System.Security.Claims;
namespace PetId.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DuenoController : ControllerBase
    {
        private readonly IDuenoRepository _duenoRepository;
        private readonly IUsuarioService _usuarioService;

        public DuenoController(IDuenoRepository duenoRepository, IUsuarioService usuarioService)
        {
            _duenoRepository = duenoRepository;
            _usuarioService = usuarioService;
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

            var usuario = User.Identity?.Name ?? "SYSTEM";

            // 1. Crear/guardar dueño
            var idDueno = await _duenoRepository.GuardarAsync(request, usuario);
            var creado = await _duenoRepository.ObtenerPorIdAsync(idDueno);

            // 2. Obtener IdUsuario desde el token (ClaimTypes.NameIdentifier)
            var idUsuarioClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (long.TryParse(idUsuarioClaim, out var idUsuario))
            {
                var asignacion = await _usuarioService.AsignarDuenoAsync(idUsuario, idDueno, usuario);

                // Si quieres, puedes incluir el resultado de la asignación en la respuesta
                if (asignacion.Codigo != 1)
                {
                    // No cortamos la creación del dueño, pero avisamos
                    return Ok(new
                    {
                        dueno = creado,
                        asignacion
                    });
                }
            }

            // 3. Respuesta normal (si no pudimos obtener IdUsuario, solo devolvemos el dueño)
            return CreatedAtAction(nameof(GetById), new { id = idDueno }, creado);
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
