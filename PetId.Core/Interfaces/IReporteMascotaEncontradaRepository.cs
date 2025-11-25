using PetId.Core.Dtos;

namespace PetId.Core.Interfaces
{
    public interface IReporteMascotaEncontradaRepository
    {
        Task<long> RegistrarAsync(ReporteMascotaEncontradaCreateDto dto);
        Task<IEnumerable<ReporteMascotaEncontradaDto>> ListarPorMascotaAsync(long idMascota);
        Task<ReporteMascotaEncontradaDto?> ObtenerPorIdAsync(long idReporte);
    }
}
