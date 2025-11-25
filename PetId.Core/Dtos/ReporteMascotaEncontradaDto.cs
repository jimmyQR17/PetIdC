namespace PetId.Core.Dtos
{
    public class ReporteMascotaEncontradaDto
    {
        public long IdReporte { get; set; }
        public long IdMascota { get; set; }
        public DateTime ReportadoUtc { get; set; }
        public string? TelefonoReportante { get; set; }
        public string? NotaReportante { get; set; }
        public string Origen { get; set; } = string.Empty;
        public DateTime FC { get; set; }
        public DateTime? FM { get; set; }
    }
}
