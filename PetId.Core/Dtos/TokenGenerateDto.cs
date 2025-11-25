namespace PetId.Core.Dtos
{
    public class TokenGenerateDto
    {
        public long IdMascota { get; set; }
        public string? UidTag { get; set; }
        public string? TipoDispositivo { get; set; }
        public int? IdVeterinariaEmision { get; set; }
        public string Usuario { get; set; } = string.Empty;
    }
}
