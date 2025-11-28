using PetId.Core.Dtos;
using PetId.Core.Dtos.Usuario;

namespace PetId.Core.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<LoginResultDto?> LoginAsync(string usuarioLogin, string password);
        Task<RegistrarUsuarioResponseDto> RegistrarUsuarioAsync(RegistrarUsuarioRequestDto request);

        Task<OperacionSimpleResponseDto> AsignarDuenoAsync(long idUsuario, long idDueno, string usuario);
    }
}
