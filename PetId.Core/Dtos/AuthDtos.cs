namespace PetId.Core.Dtos
{
    public class LoginRequestDto
    {
        public string UsuarioLogin { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResultDto
    {
        public long IdUsuario { get; set; }
        public string UsuarioLogin { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Rol { get; set; } = string.Empty;
        public long? IdDueno { get; set; }
        public int? IdVeterinario { get; set; }
    }
}
