using FrameFlow.Auth.Application.Interfaces.Repositories;
using FrameFlow.Auth.Domain.Aggregates.Usuarios;
using FrameFlow.Auth.Infrastructure.Persistence.Context;
using FrameFlow.Auth.Infrastructure.Persistence.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace FrameFlow.Auth.Infrastructure.Persistence.Repositories
{
    public class UsuarioRepository : BaseRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Usuario?> ObterPorEmailAsync(string email)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Login.Valor == email);
        }
    }
}
