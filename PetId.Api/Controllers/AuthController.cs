using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PetId.Api.Options;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PetId.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly JwtOptions _jwtOptions;

        public AuthController(IUsuarioRepository usuarioRepository, IOptions<JwtOptions> jwtOptions)
        {
            _usuarioRepository = usuarioRepository;
            _jwtOptions = jwtOptions.Value;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.UsuarioLogin) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Usuario y contraseña son obligatorios.");

            var usuario = await _usuarioRepository.LoginAsync(request.UsuarioLogin, request.Password);

            if (usuario == null)
                return Unauthorized("Credenciales incorrectas.");

            var token = GenerateJwtToken(usuario);

            return Ok(new
            {
                token,
                usuario
            });
        }

        private string GenerateJwtToken(LoginResultDto user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim("idUsuario", user.IdUsuario.ToString()),
                new Claim("username", user.UsuarioLogin),
                new Claim("IdRol", user.IdRol.ToString())
            };

            var expires = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiresMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
