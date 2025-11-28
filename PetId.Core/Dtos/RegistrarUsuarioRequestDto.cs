namespace PetId.Core.Dtos.Usuario
{
    public class RegistrarUsuarioRequestDto
    {
        public string UsuarioLogin { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int IdRol { get; set; }

        public long? IdDueno { get; set; }
        public long? IdVeterinario { get; set; }
    }
}
