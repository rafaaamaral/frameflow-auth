using FrameFlow.Auth.Application.Common.Interfaces;
using FrameFlow.Auth.Application.Interfaces.Repositories;
using FrameFlow.Auth.Application.Interfaces.Repositories.Base;
using FrameFlow.Auth.Infrastructure.Persistence.Context;
using FrameFlow.Auth.Infrastructure.Persistence.Repositories;
using FrameFlow.Auth.Infrastructure.Persistence.Repositories.Base;
using FrameFlow.Auth.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrameFlow.Auth.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IUsuarioLogadoService, UsuarioLogadoService>();

            return services;
        }
    }
}
