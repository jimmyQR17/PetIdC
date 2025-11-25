namespace PetId.Core.Dtos
{
    public class MascotaDto
    {
        public long IdMascota { get; set; }
        public byte IdEstado { get; set; }
        public long IdDueno { get; set; }
        public byte? IdEspecie { get; set; }
        public int? IdRaza { get; set; }
        public string? CodigoInterno { get; set; }
        public string? CodigoMicrochip { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? EdadAproxMeses { get; set; }
        public int? IdColor { get; set; }
        public int? IdTalla { get; set; }
        public decimal? PesoKg { get; set; }
        public string? FotoUrl { get; set; }
        public bool Castrado { get; set; }
        public string? Alergias { get; set; }
        public string? CondicionesCronicas { get; set; }
        public DateTime? FechaDefuncion { get; set; }
        public string? CausaDefuncion { get; set; }
        public string? Notas { get; set; }
    }

    public class MascotaGuardarRequestDto
    {
        public long? IdMascota { get; set; }
        public long IdDueno { get; set; }
        public byte? IdEspecie { get; set; }
        public int? IdRaza { get; set; }
        public string? CodigoInterno { get; set; }
        public string? CodigoMicrochip { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? EdadAproxMeses { get; set; }
        public int? IdColor { get; set; }
        public int? IdTalla { get; set; }
        public decimal? PesoKg { get; set; }
        public string? FotoUrl { get; set; }
        public bool Castrado { get; set; }
        public string? Alergias { get; set; }
        public string? CondicionesCronicas { get; set; }
        public DateTime? FechaDefuncion { get; set; }
        public string? CausaDefuncion { get; set; }
        public string? Notas { get; set; }
    }

    public class MascotaCambiarEstadoDto
    {
        public string CodigoEstado { get; set; } = string.Empty; // ACTIVO / INACTIVO / ELIMINADO
    }
}
