using System.Diagnostics.CodeAnalysis;

namespace FrameFlow.Auth.Application.Services.Usuarios.DTOs
{
    [ExcludeFromCodeCoverage]
    public class AutenticarUsuarioModel
    {
        public required string Login { get; set; }
        public required string Senha { get; set; }
    }
}
