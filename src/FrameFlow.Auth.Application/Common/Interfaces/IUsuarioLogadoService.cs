using System;

namespace FrameFlow.Auth.Application.Common.Interfaces
{
    public interface IUsuarioLogadoService
    {
        Guid? UniqueCode { get; }
        string? Nome { get; }
        string? Email { get; }
        string? Perfil { get; }
    }
}
