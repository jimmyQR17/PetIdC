namespace PetId.Core.Dtos
{
    public class TokenPublicoDto
    {
        public long IdTokenPublico { get; set; }
        public long IdMascota { get; set; }
        public string Token { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public DateTime EmitidoUtc { get; set; }
        public DateTime? RevocadoUtc { get; set; }
        public string? UidTag { get; set; }
        public string? TipoDispositivo { get; set; }
        public int? IdVeterinariaEmision { get; set; }
        public DateTime? FechaUltimoScan { get; set; }
        public int TotalScans { get; set; }

        // Info mascota/dueno básica
        public string NombreMascota { get; set; } = string.Empty;
        public string? FotoUrl { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public byte IdEspecie { get; set; }
        public int? IdRaza { get; set; }
        public long IdDueno { get; set; }
        public string NombresDueno { get; set; } = string.Empty;
        public string ApellidosDueno { get; set; } = string.Empty;
    }
}
