namespace PetId.Core.Dtos
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public LoginResultDto Usuario { get; set; } = new();
    }
}
