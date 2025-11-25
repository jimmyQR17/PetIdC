using System.Threading.Tasks;
using PetId.Core.Dtos;

namespace PetId.Core.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<LoginResultDto?> LoginAsync(string usuarioLogin, string password);
    }
}
