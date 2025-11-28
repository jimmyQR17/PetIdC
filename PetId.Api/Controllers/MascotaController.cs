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
    public class MascotaController : ControllerBase
    {
        private readonly IMascotaRepository _mascotaRepository;

        public MascotaController(IMascotaRepository mascotaRepository)
        {
            _mascotaRepository = mascotaRepository;
        }

        private string GetUsuarioActual()
        {
            return User.Identity?.Name
                   ?? User.FindFirst(ClaimTypes.Name)?.Value
                   ?? "SYSTEM";
        }

        private long? GetIdDuenoActual()
        {
            var claim = User.FindFirst("IdDueno")?.Value;
            if (long.TryParse(claim, out var id))
                return id;

            return null;
        }

        // ✅ Listar mascotas del dueño logueado
        // GET api/Mascota/mias
        [HttpGet("mias")]
        public async Task<IActionResult> ListarMias()
        {
            var idDueno = GetIdDuenoActual();
            if (!idDueno.HasValue)
                return BadRequest(new { mensaje = "El usuario no tiene un dueño asociado." });

            var lista = await _mascotaRepository.ListarPorDuenoAsync(idDueno.Value);
            return Ok(lista);
        }

        // ⚠️ Opcional: Listar por IdDueno arbitrario (útil para ADMIN)
        // GET api/Mascota/por-dueno/1
        [HttpGet("por-dueno/{idDueno:long}")]
        public async Task<IActionResult> ListarPorDueno(long idDueno)
        {
            var lista = await _mascotaRepository.ListarPorDuenoAsync(idDueno);
            return Ok(lista);
        }

        // GET api/Mascota/5
        [HttpGet("{idMascota:long}")]
        public async Task<IActionResult> ObtenerPorId(long idMascota)
        {
            var mascota = await _mascotaRepository.ObtenerPorIdAsync(idMascota);
            if (mascota == null)
                return NotFound();

            return Ok(mascota);
        }

        // POST api/Mascota
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] MascotaGuardarRequestDto request)
        {
            var usuario = GetUsuarioActual();
            var idDueno = GetIdDuenoActual();

            if (!idDueno.HasValue)
                return BadRequest(new { mensaje = "El usuario no tiene un dueño asociado para registrar mascotas." });

            // Forzamos que la mascota sea del dueño logueado
            request.IdDueno = idDueno.Value;

            var id = await _mascotaRepository.GuardarAsync(request, usuario);
            var mascota = await _mascotaRepository.ObtenerPorIdAsync(id);

            return CreatedAtAction(nameof(ObtenerPorId), new { idMascota = id }, mascota);
        }

        // PUT api/Mascota/5
        [HttpPut("{idMascota:long}")]
        public async Task<IActionResult> Actualizar(long idMascota, [FromBody] MascotaGuardarRequestDto request)
        {
            var usuario = GetUsuarioActual();

            request.IdMascota = idMascota;
            // aquí podrías validar que la mascota pertenezca al dueño actual (TO-DO)

            await _mascotaRepository.GuardarAsync(request, usuario);
            var mascota = await _mascotaRepository.ObtenerPorIdAsync(idMascota);

            return Ok(mascota);
        }

        // PATCH api/Mascota/5/estado
        [HttpPatch("{idMascota:long}/estado")]
        public async Task<IActionResult> CambiarEstado(long idMascota, [FromBody] MascotaCambiarEstadoDto request)
        {
            var usuario = GetUsuarioActual();
            // también aquí podrías validar pertenencia

            await _mascotaRepository.CambiarEstadoAsync(idMascota, request.CodigoEstado, usuario);

            var mascota = await _mascotaRepository.ObtenerPorIdAsync(idMascota);
            return Ok(mascota);
        }
    }
}
