using PetId.Core.Dtos;
using PetId.Core.Interfaces;

namespace PetId.Core.Services
{
    public class ReporteMascotaEncontradaService : IReporteMascotaEncontradaService
    {
        private readonly IReporteMascotaEncontradaRepository _repository;

        public ReporteMascotaEncontradaService(IReporteMascotaEncontradaRepository repository)
        {
            _repository = repository;
        }

        public Task<long> RegistrarAsync(ReporteMascotaEncontradaCreateDto dto)
            => _repository.RegistrarAsync(dto);

        public Task<IEnumerable<ReporteMascotaEncontradaDto>> ListarPorMascotaAsync(long idMascota)
            => _repository.ListarPorMascotaAsync(idMascota);

        public Task<ReporteMascotaEncontradaDto?> ObtenerPorIdAsync(long idReporte)
            => _repository.ObtenerPorIdAsync(idReporte);
    }
}
