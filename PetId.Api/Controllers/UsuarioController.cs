using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PetId.Core.Dtos;
using PetId.Core.Dtos.Usuario;
using PetId.Core.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PetId.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IConfiguration _configuration;

        public UsuarioController(IUsuarioService usuarioService, IConfiguration configuration)
        {
            _usuarioService = usuarioService;
            _configuration = configuration;
        }

        // ======================
        // REGISTRO
        // ======================
        [HttpPost("registrar")]
        [AllowAnonymous]
        public async Task<ActionResult<RegistrarUsuarioResponseDto>> Registrar(
     [FromBody] RegistrarUsuarioRequestDto request)
        {
            try
            {
                var result = await _usuarioService.RegistrarUsuarioAsync(request);

                if (result == null)
                    return StatusCode(500, new { codigo = 0, mensaje = "Error al registrar usuario (resultado nulo)." });

                if (result.Codigo != 1)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                // SOLO PARA DEBUG
                return StatusCode(500, new
                {
                    codigo = 0,
                    mensaje = "Error inesperado (debug).",
                    detalle = ex.Message   // 👈 aquí veremos qué se rompe realmente
                });
            }
        }


        // ======================
        // LOGIN (con JWT)
        // ======================
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                var usuario = await _usuarioService.LoginAsync(request.UsuarioLogin, request.Password);

                if (usuario == null)
                    return Unauthorized(new { codigo = -1, mensaje = "Usuario o contraseña incorrectos." });

                // 1. Leer configuración JWT
                var jwtSection = _configuration.GetSection("Jwt");
                var keyString = jwtSection["Key"]!;
                var issuer = jwtSection["Issuer"];
                var audience = jwtSection["Audience"];

                // 2. Crear clave y credenciales
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // 3. Claims
                var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, usuario.IdUsuario.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, usuario.UsuarioLogin),
                    new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                    new Claim(ClaimTypes.Name, usuario.UsuarioLogin),

                    // Rol usando IdRol
                    new Claim("IdRol", usuario.IdRol.ToString())
                };

                if (!string.IsNullOrEmpty(usuario.Email))
                    claims.Add(new Claim(JwtRegisteredClaimNames.Email, usuario.Email!));

                if (usuario.IdDueno.HasValue)
                    claims.Add(new Claim("IdDueno", usuario.IdDueno.Value.ToString()));

                if (usuario.IdVeterinario.HasValue)
                    claims.Add(new Claim("IdVeterinario", usuario.IdVeterinario.Value.ToString()));

                // 4. Tiempo de expiración (lee de config si existe, sino 60 min)
                int minutosExp = 60;
                int.TryParse(jwtSection["ExpiresMinutes"], out minutosExp);

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    notBefore: DateTime.UtcNow,
                    expires: DateTime.UtcNow.AddMinutes(minutosExp),
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                var response = new LoginResponseDto
                {
                    Token = tokenString,
                    Usuario = usuario
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    codigo = 0,
                    mensaje = "Ocurrió un error inesperado al intentar iniciar sesión."
                });
            }
        }
    }
}
