using FrameFlow.Auth.Application.Interfaces.Services;
using FrameFlow.Auth.Application.Services.Usuarios;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;

namespace FrameFlow.Auth.Application.Services.DependencyInjection
{
    [ExcludeFromCodeCoverage]
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}
