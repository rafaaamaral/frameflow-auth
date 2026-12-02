using FrameFlow.Auth.Application.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace FrameFlow.Auth.IntegrationTests.Fixtures
{
    public class AuthApiFactory : WebApplicationFactory<Program>
    {
        public const string SecretKey = "chave-de-teste-integracao-com-no-minimo-32-bytes";
        public const string Issuer = "FrameFlow.Auth";
        public const string Audience = "FrameFlow.Auth";

        public Mock<IUsuarioService> UsuarioServiceMock { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=localhost;Port=1;Database=nao_utilizado;Username=nao_utilizado;Password=nao_utilizado");
            builder.UseSetting("Jwt:SecretKey", SecretKey);
            builder.UseSetting("Jwt:Issuer", Issuer);
            builder.UseSetting("Jwt:Audience", Audience);
            builder.UseSetting("Jwt:ExpirationMinutes", "60");

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IUsuarioService>();
                services.AddScoped(_ => UsuarioServiceMock.Object);
            });
        }
    }
}
