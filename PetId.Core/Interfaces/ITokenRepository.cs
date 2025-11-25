using PetId.Core.Dtos;

namespace PetId.Core.Interfaces
{
    public interface ITokenRepository
    {
        Task<TokenPublicoDto?> GenerarAsync(TokenGenerateDto dto);
        Task<TokenPublicoDto?> ObtenerPorTokenAsync(string token);
        Task<TokenPublicoDto?> RegistrarScanAsync(string token);
        Task<bool> RevocarAsync(long idTokenPublico, string usuario);
    }
}
