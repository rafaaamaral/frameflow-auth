using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using FrameFlow.Auth.IntegrationTests.Fixtures;
using FrameFlow.Auth.IntegrationTests.Helpers;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace FrameFlow.Auth.IntegrationTests
{
    public class AuthenticationIntegrationTests : IClassFixture<AuthApiFactory>
    {
        private const string MeEndpoint = "/api/auth/me";

        private readonly AuthApiFactory _factory;

        public AuthenticationIntegrationTests(AuthApiFactory factory)
        {
            _factory = factory;
        }

        private HttpClient CriarClienteComToken(string token)
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        private void ConfigurarUsuario(Guid uniqueCode)
        {
            _factory.UsuarioServiceMock
                .Setup(s => s.ObterPorUniqueCodeAsync(uniqueCode))
                .ReturnsAsync(new UsuarioModel
                {
                    UniqueCode = uniqueCode,
                    Nome = "Maria Silva",
                    Login = "maria.silva@exemplo.com",
                    Documento = "11144477735",
                });
        }

        [Fact]
        public async Task Me_ComTokenValido_RetornaOkComUsuarioAutenticado()
        {
            var uniqueCode = Guid.NewGuid();
            ConfigurarUsuario(uniqueCode);
            var client = CriarClienteComToken(TokenFactory.CriarValido(uniqueCode));

            var response = await client.GetAsync(MeEndpoint);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var usuario = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(uniqueCode.ToString(), usuario.GetProperty("uniqueCode").GetString());
            Assert.Equal("maria.silva@exemplo.com", usuario.GetProperty("login").GetString());
        }

        [Fact]
        public async Task Me_ComTokenExpirado_RetornaUnauthorized()
        {
            var client = CriarClienteComToken(TokenFactory.CriarExpirado(Guid.NewGuid()));

            var response = await client.GetAsync(MeEndpoint);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Me_ComAssinaturaInvalida_RetornaUnauthorized()
        {
            var client = CriarClienteComToken(TokenFactory.CriarComAssinaturaInvalida(Guid.NewGuid()));

            var response = await client.GetAsync(MeEndpoint);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Me_ComEmissorInvalido_RetornaUnauthorized()
        {
            var client = CriarClienteComToken(TokenFactory.CriarComEmissorInvalido(Guid.NewGuid()));

            var response = await client.GetAsync(MeEndpoint);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Me_ComAudienciaInvalida_RetornaUnauthorized()
        {
            var client = CriarClienteComToken(TokenFactory.CriarComAudienciaInvalida(Guid.NewGuid()));

            var response = await client.GetAsync(MeEndpoint);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Me_IdentificaUsuarioPelaClaimSub()
        {
            var uniqueCode = Guid.NewGuid();
            ConfigurarUsuario(uniqueCode);
            var client = CriarClienteComToken(TokenFactory.CriarValido(uniqueCode));

            await client.GetAsync(MeEndpoint);

            _factory.UsuarioServiceMock.Verify(s => s.ObterPorUniqueCodeAsync(uniqueCode), Times.Once);
        }

        [Fact]
        public async Task Me_SemAutenticacao_RetornaUnauthorized()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync(MeEndpoint);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Me_NaoRetornaInformacoesSensiveis()
        {
            var uniqueCode = Guid.NewGuid();
            ConfigurarUsuario(uniqueCode);
            var client = CriarClienteComToken(TokenFactory.CriarValido(uniqueCode));

            var response = await client.GetAsync(MeEndpoint);
            var json = await response.Content.ReadAsStringAsync();
            var usuario = JsonDocument.Parse(json).RootElement;

            var propriedades = usuario.EnumerateObject().Select(p => p.Name.ToLowerInvariant()).ToArray();
            Assert.DoesNotContain(propriedades, p => p.Contains("senha") || p.Contains("password") || p.Contains("hash"));
            Assert.DoesNotContain("$2", json);
        }

        [Fact]
        public async Task Login_SemAutenticacao_NaoRetornaUnauthorized()
        {
            _factory.UsuarioServiceMock
                .Setup(s => s.AutenticarAsync(It.IsAny<AutenticarUsuarioModel>()))
                .ReturnsAsync(new TokenUsuarioModel
                {
                    AccessToken = "token",
                    TokenType = "Bearer",
                    ExpiresIn = 3600,
                });
            var client = _factory.CreateClient();

            var response = await client.PostAsJsonAsync("/api/auth/login", new
            {
                login = "maria.silva@exemplo.com",
                senha = "Senha@123",
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Register_SemAutenticacao_NaoRetornaUnauthorized()
        {
            var uniqueCode = Guid.NewGuid();
            _factory.UsuarioServiceMock
                .Setup(s => s.CadastrarAsync(It.IsAny<CadastrarUsuarioModel>()))
                .ReturnsAsync(new UsuarioCadastradoModel
                {
                    UniqueCode = uniqueCode,
                    Nome = "Maria Silva",
                    Login = "maria.silva@exemplo.com",
                    Documento = "11144477735",
                });
            var client = _factory.CreateClient();

            var response = await client.PostAsJsonAsync("/api/auth/register", new
            {
                nome = "Maria Silva",
                login = "maria.silva@exemplo.com",
                documento = "111.444.777-35",
                senha = "Senha@123",
            });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
    }
}
