using PetId.Core.Dtos;
using PetId.Core.Interfaces;

namespace PetId.Core.Services
{
    public class TokenService : ITokenService
    {
        private readonly ITokenRepository _tokenRepository;

        public TokenService(ITokenRepository tokenRepository)
        {
            _tokenRepository = tokenRepository;
        }

        public Task<TokenPublicoDto?> GenerarAsync(TokenGenerateDto dto)
            => _tokenRepository.GenerarAsync(dto);

        public Task<TokenPublicoDto?> ObtenerPorTokenAsync(string token)
            => _tokenRepository.ObtenerPorTokenAsync(token);

        public Task<TokenPublicoDto?> RegistrarScanAsync(string token)
            => _tokenRepository.RegistrarScanAsync(token);

        public Task<bool> RevocarAsync(long idTokenPublico, string usuario)
            => _tokenRepository.RevocarAsync(idTokenPublico, usuario);
    }
}
