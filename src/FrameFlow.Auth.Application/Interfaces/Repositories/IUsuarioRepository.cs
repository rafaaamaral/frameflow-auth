using FrameFlow.Auth.Application.Interfaces.Repositories.Base;
using FrameFlow.Auth.Domain.Aggregates.Usuarios;

namespace FrameFlow.Auth.Application.Interfaces.Repositories
{
    public interface IUsuarioRepository : IBaseRepository<Usuario>
    {
        Task<Usuario?> ObterPorEmailAsync(string email);
    }
}
