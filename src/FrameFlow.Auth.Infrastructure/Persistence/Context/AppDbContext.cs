using FrameFlow.Auth.Application.Common.Interfaces;
using FrameFlow.Auth.Domain.Aggregates.Usuarios;
using FrameFlow.Auth.Domain.Common.Entities;
using FrameFlow.Auth.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FrameFlow.Auth.Infrastructure.Persistence.Context
{
    public class AppDbContext : DbContext
    {
        private readonly IUsuarioLogadoService _usuarioLogadoService;
        public DbSet<Usuario> Usuarios { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options, IUsuarioLogadoService usuarioLogadoService)
            : base(options)
        {
            _usuarioLogadoService = usuarioLogadoService;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var userId = _usuarioLogadoService.UniqueCode ?? Guid.Empty;

            foreach (var entry in ChangeTracker.Entries<Audit>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DataCriacao = DateTime.UtcNow;
                    entry.Entity.Ativo = true;
                    entry.Entity.CriadoPor = userId;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.DataAlteracao = DateTime.UtcNow;
                    entry.Entity.AlteradoPor = userId;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
