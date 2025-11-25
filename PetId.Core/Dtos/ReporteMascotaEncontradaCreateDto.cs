namespace PetId.Core.Dtos
{
    public class ReporteMascotaEncontradaCreateDto
    {
        public long IdMascota { get; set; }
        public string? TelefonoReportante { get; set; }
        public string? NotaReportante { get; set; }
        public string Origen { get; set; } = "public-url"; // o el que uses por defecto
        public string? Usuario { get; set; }
    }
}
