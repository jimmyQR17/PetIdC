using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetId.Core.Dtos;
using PetId.Core.Interfaces;

namespace PetId.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReporteMascotaController : ControllerBase
    {
        private readonly IReporteMascotaEncontradaService _service;

        public ReporteMascotaController(IReporteMascotaEncontradaService service)
        {
            _service = service;
        }

        /// <summary>
        /// Registra un reporte de mascota encontrada (puede ser público).
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<long>> Registrar([FromBody] ReporteMascotaEncontradaCreateDto request)
        {
            var id = await _service.RegistrarAsync(request);
            return Ok(id);
        }

        /// <summary>
        /// Lista los reportes de una mascota.
        /// </summary>
        [HttpGet("mascota/{idMascota:long}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ReporteMascotaEncontradaDto>>> ListarPorMascota(long idMascota)
        {
            var lista = await _service.ListarPorMascotaAsync(idMascota);
            return Ok(lista);
        }

        /// <summary>
        /// Obtiene un reporte específico por su Id.
        /// </summary>
        [HttpGet("{idReporte:long}")]
        [Authorize]
        public async Task<ActionResult<ReporteMascotaEncontradaDto>> ObtenerPorId(long idReporte)
        {
            var reporte = await _service.ObtenerPorIdAsync(idReporte);
            if (reporte == null)
                return NotFound();

            return Ok(reporte);
        }
    }
}
