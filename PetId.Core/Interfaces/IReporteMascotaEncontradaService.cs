using PetId.Core.Dtos;

namespace PetId.Core.Interfaces
{
    public interface IReporteMascotaEncontradaService
    {
        Task<long> RegistrarAsync(ReporteMascotaEncontradaCreateDto dto);
        Task<IEnumerable<ReporteMascotaEncontradaDto>> ListarPorMascotaAsync(long idMascota);
        Task<ReporteMascotaEncontradaDto?> ObtenerPorIdAsync(long idReporte);
    }
}
