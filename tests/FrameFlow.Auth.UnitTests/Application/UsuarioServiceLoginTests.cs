using FrameFlow.Auth.Application.Exceptions;
using FrameFlow.Auth.Application.Interfaces.Repositories;
using FrameFlow.Auth.Application.Interfaces.Services;
using FrameFlow.Auth.Application.Services.Usuarios;
using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using FrameFlow.Auth.Domain.Aggregates.Usuarios;
using FrameFlow.Auth.Domain.Exceptions;
using Moq;
using System.Text.Json;

namespace FrameFlow.Auth.UnitTests.Application
{
    public class UsuarioServiceLoginTests
    {
        private const string Senha = "Senha@123";
        private const string Cpf = "11144477735";
        private const string Email = "usuario@exemplo.com";
        private const string MensagemCredenciais = "E-mail ou senha inválidos.";

        private readonly Mock<IUsuarioRepository> _repositorioMock = new();
        private readonly Mock<ITokenService> _tokenServiceMock = new();
        private readonly Usuario _usuario;
        private readonly UsuarioService _service;

        public UsuarioServiceLoginTests()
        {
            _usuario = Usuario.Criar(Guid.NewGuid(), "Maria", Email, Cpf, Senha);
            _usuario.Ativo = true;

            _repositorioMock
                .Setup(r => r.ObterPorEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((string email) => email == Email ? _usuario : null);

            _tokenServiceMock
                .Setup(t => t.GerarToken(It.IsAny<UsuarioModel>()))
                .Returns(new TokenUsuarioModel { AccessToken = "token-gerado", ExpiresIn = 3600 });

            _service = new UsuarioService(_repositorioMock.Object, _tokenServiceMock.Object);
        }

        private static AutenticarUsuarioModel CriarModelo(string login = Email, string senha = Senha) =>
            new()
            {
                Login = login,
                Senha = senha,
            };

        [Fact]
        public async Task AutenticarAsync_ComCredenciaisValidas_RetornaTokenBearer()
        {
            var resultado = await _service.AutenticarAsync(CriarModelo());

            Assert.Equal("token-gerado", resultado.AccessToken);
            Assert.Equal("Bearer", resultado.TokenType);
            Assert.Equal(3600, resultado.ExpiresIn);
            _tokenServiceMock.Verify(t => t.GerarToken(It.Is<UsuarioModel>(u =>
                u.UniqueCode == _usuario.UniqueCode && u.Login == Email && u.Nome == "Maria")), Times.Once);
        }

        [Fact]
        public async Task AutenticarAsync_ComEmailComEspacosEMaiusculas_NormalizaAntesDeConsultar()
        {
            var resultado = await _service.AutenticarAsync(CriarModelo(login: "  Usuario@Exemplo.COM  "));

            Assert.NotNull(resultado);
            _repositorioMock.Verify(r => r.ObterPorEmailAsync(Email), Times.Once);
        }

        [Fact]
        public async Task AutenticarAsync_UsuarioInexistente_LancaCredenciaisInvalidasSemGerarToken()
        {
            var ex = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
                _service.AutenticarAsync(CriarModelo(login: "naoexiste@exemplo.com")));

            Assert.Equal(MensagemCredenciais, ex.Message);
            _tokenServiceMock.Verify(t => t.GerarToken(It.IsAny<UsuarioModel>()), Times.Never);
        }

        [Fact]
        public async Task AutenticarAsync_SenhaIncorreta_LancaCredenciaisInvalidasSemGerarToken()
        {
            var ex = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
                _service.AutenticarAsync(CriarModelo(senha: "Errada@123")));

            Assert.Equal(MensagemCredenciais, ex.Message);
            _tokenServiceMock.Verify(t => t.GerarToken(It.IsAny<UsuarioModel>()), Times.Never);
        }

        [Fact]
        public async Task AutenticarAsync_UsuarioInexistenteEsenhaIncorreta_RetornamMesmaMensagem()
        {
            var inexistente = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
                _service.AutenticarAsync(CriarModelo(login: "naoexiste@exemplo.com")));
            var senhaIncorreta = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
                _service.AutenticarAsync(CriarModelo(senha: "Errada@123")));

            Assert.Equal(inexistente.Message, senhaIncorreta.Message);
        }

        [Fact]
        public async Task AutenticarAsync_UsuarioInativo_LancaCredenciaisInvalidasSemGerarToken()
        {
            _usuario.Ativo = false;

            var ex = await Assert.ThrowsAsync<CredenciaisInvalidasException>(() => _service.AutenticarAsync(CriarModelo()));

            Assert.Equal(MensagemCredenciais, ex.Message);
            _tokenServiceMock.Verify(t => t.GerarToken(It.IsAny<UsuarioModel>()), Times.Never);
        }

        [Theory]
        [InlineData("", Senha)]
        [InlineData("   ", Senha)]
        [InlineData(Email, "")]
        [InlineData(Email, "   ")]
        public async Task AutenticarAsync_ComLoginOuSenhaVazios_LancaDomainException(string login, string senha)
        {
            var ex = await Assert.ThrowsAsync<DomainException>(() => _service.AutenticarAsync(CriarModelo(login, senha)));

            Assert.Equal("E-mail e senha são obrigatórios.", ex.Message);
            _repositorioMock.Verify(r => r.ObterPorEmailAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task AutenticarAsync_NaoExpoeSenhaNemHashNaResposta()
        {
            var resultado = await _service.AutenticarAsync(CriarModelo());

            var propriedades = typeof(TokenUsuarioModel).GetProperties().Select(p => p.Name);
            Assert.DoesNotContain("Senha", propriedades);
            Assert.DoesNotContain("Hash", propriedades);

            var json = JsonSerializer.Serialize(resultado);
            Assert.DoesNotContain(Senha, json);
            Assert.DoesNotContain("$2", json);
        }

        [Fact]
        public async Task ObterPorEmailAsync_NaoExpoeSenhaNemHash()
        {
            var resultado = await _service.ObterPorEmailAsync(Email);

            var propriedades = typeof(UsuarioModel).GetProperties().Select(p => p.Name);
            Assert.DoesNotContain("Senha", propriedades);

            var json = JsonSerializer.Serialize(resultado);
            Assert.DoesNotContain(Senha, json);
            Assert.DoesNotContain("$2", json);
            Assert.Equal(Email, resultado.Login);
        }

        [Fact]
        public async Task ObterPorEmailAsync_UsuarioInexistente_LancaNotFoundException()
        {
            await Assert.ThrowsAsync<FrameFlow.Auth.Application.Exceptions.NotFoundException>(() =>
                _service.ObterPorEmailAsync("naoexiste@exemplo.com"));
        }
    }
}
