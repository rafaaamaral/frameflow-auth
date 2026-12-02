using FrameFlow.Auth.Application.Services.Usuarios.DTOs;

namespace FrameFlow.Auth.Application.Interfaces.Services
{
    public interface ITokenService
    {
        TokenUsuarioModel GerarToken(UsuarioModel usuario);
    }
}
