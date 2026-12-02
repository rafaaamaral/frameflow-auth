using System.Diagnostics.CodeAnalysis;

namespace FrameFlow.Auth.Application.Services.Usuarios.DTOs
{
    [ExcludeFromCodeCoverage]
    public class TokenUsuarioModel
    {
        public required string AccessToken { get; set; }
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }
    }
}
