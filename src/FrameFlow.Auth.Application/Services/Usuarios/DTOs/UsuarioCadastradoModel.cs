using System;
using System.Diagnostics.CodeAnalysis;

namespace FrameFlow.Auth.Application.Services.Usuarios.DTOs
{
    [ExcludeFromCodeCoverage]
    public class UsuarioCadastradoModel
    {
        public Guid UniqueCode { get; set; }
        public required string Nome { get; set; }
        public required string Login { get; set; }
        public required string Documento { get; set; }
    }
}
