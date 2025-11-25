using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;

namespace PetId.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public TokenController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        /// <summary>
        /// Genera o reasigna un token público para una mascota.
        /// </summary>
        [HttpPost]
        [Authorize] // si quieres que solo usuarios logueados puedan generar
        public async Task<ActionResult<TokenPublicoDto>> Generar([FromBody] TokenGenerateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Usuario))
                request.Usuario = User.Identity?.Name ?? "system";

            var result = await _tokenService.GenerarAsync(request);
            if (result == null)
                return BadRequest("No se pudo generar el token.");

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la información pública de un token (por ejemplo, desde un QR).
        /// </summary>
        [HttpGet("{token}")]
        [AllowAnonymous]
        public async Task<ActionResult<TokenPublicoDto>> ObtenerPorToken(string token)
        {
            var result = await _tokenService.ObtenerPorTokenAsync(token);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Registra un escaneo del token (incrementa contador y fecha de último scan).
        /// </summary>
        [HttpPost("{token}/scan")]
        [AllowAnonymous]
        public async Task<ActionResult<TokenPublicoDto>> RegistrarScan(string token)
        {
            var result = await _tokenService.RegistrarScanAsync(token);
            if (result == null)
                return NotFound("Token no válido o inactivo.");

            return Ok(result);
        }

        /// <summary>
        /// Revoca (desactiva) un token público.
        /// </summary>
        [HttpDelete("{idTokenPublico:long}")]
        [Authorize]
        public async Task<IActionResult> Revocar(long idTokenPublico)
        {
            var usuario = User.Identity?.Name ?? "system";
            var ok = await _tokenService.RevocarAsync(idTokenPublico, usuario);

            if (!ok)
                return NotFound();

            return NoContent();
        }
    }
}
