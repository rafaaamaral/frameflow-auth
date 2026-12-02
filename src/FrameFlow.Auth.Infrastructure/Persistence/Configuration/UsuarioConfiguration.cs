using FrameFlow.Auth.Domain.Aggregates.Usuarios;
using FrameFlow.Auth.Infrastructure.Persistence.Configuration.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrameFlow.Auth.Infrastructure.Persistence.Configuration
{
    public class UsuarioConfiguration : AuditConfiguration<Usuario>
    {
        public override void Configure(EntityTypeBuilder<Usuario> builder)
        {
            base.Configure(builder);

            builder.ToTable("Usuario");

            builder.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            builder.OwnsOne(c => c.Login, d =>
            {
                d.Property(p => p.Valor).IsRequired().HasMaxLength(50).HasColumnName("Login");
                d.HasIndex(p => p.Valor).IsUnique();
            });
            builder.OwnsOne(c => c.Documento, d =>
            {
                d.Property(p => p.Valor).IsRequired().HasMaxLength(20).HasColumnName("Documento");
                d.HasIndex(p => p.Valor).IsUnique();
            });
            builder.Property(c => c.Senha).IsRequired().HasMaxLength(200);
        }
    }
}
