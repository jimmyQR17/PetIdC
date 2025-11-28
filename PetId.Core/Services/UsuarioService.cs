using PetId.Core.Dtos;
using PetId.Core.Dtos.Usuario;
using PetId.Core.Interfaces;

namespace PetId.Core.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public Task<LoginResultDto?> LoginAsync(string usuarioLogin, string password)
            => _repository.LoginAsync(usuarioLogin, password);

        public Task<RegistrarUsuarioResponseDto> RegistrarUsuarioAsync(RegistrarUsuarioRequestDto request)
            => _repository.RegistrarUsuarioAsync(request);

        public Task<OperacionSimpleResponseDto> AsignarDuenoAsync(long idUsuario, long idDueno, string usuario)
            => _repository.AsignarDuenoAsync(idUsuario, idDueno, usuario);
    }
}
