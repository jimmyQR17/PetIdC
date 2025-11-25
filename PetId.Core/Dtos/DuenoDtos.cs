namespace PetId.Core.Dtos
{
    public class DuenoDto
    {
        public long IdDueno { get; set; }
        public byte IdEstado { get; set; }
        public string CodigoEstado { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string? TipoDocumento { get; set; }
        public string? Documento { get; set; }
        public string? Genero { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string? Email { get; set; }
        public bool AceptaComunicaciones { get; set; }
        public bool AceptaTerminos { get; set; }
        public DateTime? FechaAceptaTerminos { get; set; }
    }

    public class DuenoGuardarRequestDto
    {
        public long? IdDueno { get; set; } // null o 0 = nuevo
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string? TipoDocumento { get; set; }
        public string? Documento { get; set; }
        public string? Genero { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string? Email { get; set; }
        public bool AceptaComunicaciones { get; set; }
        public bool AceptaTerminos { get; set; }
    }

    public class DuenoCambiarEstadoRequestDto
    {
        public string CodigoEstado { get; set; } = string.Empty; // ACTIVO / INACTIVO / ELIMINADO
    }
}
