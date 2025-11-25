using PetId.Core.Dtos;

namespace PetId.Core.Interfaces
{
    public interface IDuenoRepository
    {
        Task<IEnumerable<DuenoDto>> ListarAsync();
        Task<DuenoDto?> ObtenerPorIdAsync(long idDueno);
        Task<long> GuardarAsync(DuenoGuardarRequestDto request, string usuario);
        Task CambiarEstadoAsync(long idDueno, string codigoEstado, string usuario);
    }
}
