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
            // usamos el claim "username" que pusimos en el JWT
            return User.FindFirst("username")?.Value ?? "SYSTEM";
        }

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

            await _mascotaRepository.GuardarAsync(request, usuario);
            var mascota = await _mascotaRepository.ObtenerPorIdAsync(idMascota);

            return Ok(mascota);
        }

        // PATCH api/Mascota/5/estado
        [HttpPatch("{idMascota:long}/estado")]
        public async Task<IActionResult> CambiarEstado(long idMascota, [FromBody] MascotaCambiarEstadoDto request)
        {
            var usuario = GetUsuarioActual();

            await _mascotaRepository.CambiarEstadoAsync(idMascota, request.CodigoEstado, usuario);

            var mascota = await _mascotaRepository.ObtenerPorIdAsync(idMascota);
            return Ok(mascota);
        }
    }
}
