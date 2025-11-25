using PetId.Core.Dtos;

namespace PetId.Core.Interfaces
{
    public interface IMascotaRepository
    {
        Task<IEnumerable<MascotaDto>> ListarPorDuenoAsync(long idDueno);
        Task<MascotaDto?> ObtenerPorIdAsync(long idMascota);
        Task<long> GuardarAsync(MascotaGuardarRequestDto request, string usuario);
        Task CambiarEstadoAsync(long idMascota, string codigoEstado, string usuario);
    }
}
