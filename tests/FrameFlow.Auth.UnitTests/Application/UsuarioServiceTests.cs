using FrameFlow.Auth.Application.Exceptions;
using FrameFlow.Auth.Application.Interfaces.Repositories;
using FrameFlow.Auth.Application.Interfaces.Services;
using FrameFlow.Auth.Application.Services.Usuarios;
using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using FrameFlow.Auth.Domain.Aggregates.Usuarios;
using FrameFlow.Auth.Domain.Exceptions;
using Moq;
using System.Linq.Expressions;
using System.Text.Json;

namespace FrameFlow.Auth.UnitTests.Application
{
    public class UsuarioServiceTests
    {
        private const string Senha = "Senha@123";
        private const string Cpf = "11144477735";
        private const string Cnpj = "11222333000181";

        private readonly Mock<IUsuarioRepository> _repositorioMock = new();
        private readonly Mock<ITokenService> _tokenServiceMock = new();
        private readonly List<Usuario> _usuariosExistentes = new();
        private readonly UsuarioService _service;

        public UsuarioServiceTests()
        {
            _repositorioMock
                .Setup(r => r.ExistsAsync(It.IsAny<Expression<Func<Usuario, bool>>>()))
                .ReturnsAsync((Expression<Func<Usuario, bool>> predicate) => _usuariosExistentes.Any(predicate.Compile()));

            _repositorioMock
                .Setup(r => r.AddAsync(It.IsAny<Usuario>()))
                .ReturnsAsync((Usuario usuario) => usuario);

            _service = new UsuarioService(_repositorioMock.Object, _tokenServiceMock.Object);
        }

        private static CadastrarUsuarioModel CriarModelo(
            string login = "usuario@exemplo.com",
            string documento = Cpf,
            string senha = Senha,
            string nome = "Maria") =>
            new()
            {
                Nome = nome,
                Login = login,
                Documento = documento,
                Senha = senha,
            };

        [Fact]
        public async Task CadastrarAsync_ComDadosValidos_PersisteUsuarioERetornaResposta()
        {
            var resultado = await _service.CadastrarAsync(CriarModelo());

            Assert.NotEqual(Guid.Empty, resultado.UniqueCode);
            Assert.Equal("Maria", resultado.Nome);
            Assert.Equal("usuario@exemplo.com", resultado.Login);
            Assert.Equal(Cpf, resultado.Documento);
            _repositorioMock.Verify(r => r.AddAsync(It.Is<Usuario>(u =>
                u.UniqueCode == resultado.UniqueCode && u.Login.Valor == "usuario@exemplo.com")), Times.Once);
        }

        [Fact]
        public async Task CadastrarAsync_NormalizaEmailComEspacosEMaiusculas()
        {
            var resultado = await _service.CadastrarAsync(CriarModelo(login: "  Usuario@Exemplo.COM  "));

            Assert.Equal("usuario@exemplo.com", resultado.Login);
            _repositorioMock.Verify(r => r.AddAsync(It.Is<Usuario>(u => u.Login.Valor == "usuario@exemplo.com")), Times.Once);
        }

        [Fact]
        public async Task CadastrarAsync_ComDocumentoFormatado_PersisteApenasDigitos()
        {
            var resultado = await _service.CadastrarAsync(CriarModelo(documento: "11.222.333/0001-81"));

            Assert.Equal(Cnpj, resultado.Documento);
            _repositorioMock.Verify(r => r.AddAsync(It.Is<Usuario>(u => u.Documento.Valor == Cnpj)), Times.Once);
        }

        [Fact]
        public async Task CadastrarAsync_ComEmailDuplicado_LancaConflictException()
        {
            _usuariosExistentes.Add(Usuario.Criar(Guid.NewGuid(), "Outro", "usuario@exemplo.com", Cnpj, Senha));

            var ex = await Assert.ThrowsAsync<ConflictException>(() => _service.CadastrarAsync(CriarModelo()));

            Assert.Equal("Já existe um usuário cadastrado com este e-mail.", ex.Message);
            _repositorioMock.Verify(r => r.AddAsync(It.IsAny<Usuario>()), Times.Never);
        }

        [Fact]
        public async Task CadastrarAsync_ComEmailDuplicadoEmFormatoDiferente_LancaConflictException()
        {
            _usuariosExistentes.Add(Usuario.Criar(Guid.NewGuid(), "Outro", "usuario@exemplo.com", Cnpj, Senha));

            var ex = await Assert.ThrowsAsync<ConflictException>(() =>
                _service.CadastrarAsync(CriarModelo(login: " USUARIO@exemplo.com ")));

            Assert.Equal("Já existe um usuário cadastrado com este e-mail.", ex.Message);
            _repositorioMock.Verify(r => r.AddAsync(It.IsAny<Usuario>()), Times.Never);
        }

        [Fact]
        public async Task CadastrarAsync_ComDocumentoDuplicado_LancaConflictException()
        {
            _usuariosExistentes.Add(Usuario.Criar(Guid.NewGuid(), "Outro", "outro@exemplo.com", Cpf, Senha));

            var ex = await Assert.ThrowsAsync<ConflictException>(() => _service.CadastrarAsync(CriarModelo()));

            Assert.Equal("Já existe um usuário cadastrado com este documento.", ex.Message);
            _repositorioMock.Verify(r => r.AddAsync(It.IsAny<Usuario>()), Times.Never);
        }

        [Fact]
        public async Task CadastrarAsync_NaoExpoeSenhaNemHashNaResposta()
        {
            var resultado = await _service.CadastrarAsync(CriarModelo());

            var propriedades = typeof(UsuarioCadastradoModel).GetProperties().Select(p => p.Name);
            Assert.DoesNotContain("Senha", propriedades);
            Assert.DoesNotContain("Hash", propriedades);

            var json = JsonSerializer.Serialize(resultado);
            Assert.DoesNotContain(Senha, json);
            Assert.DoesNotContain("$2", json);
        }

        [Theory]
        [InlineData("", Cpf, Senha, "Maria", "Email obrigatório.")]
        [InlineData("usuario.exemplo.com", Cpf, Senha, "Maria", "Email inválido.")]
        [InlineData("usuario@exemplo.com", "11144477736", Senha, "Maria", "Documento inválido.")]
        [InlineData("usuario@exemplo.com", Cpf, "curta", "Maria", "A senha deve ter no mínimo 8 caracteres.")]
        [InlineData("usuario@exemplo.com", Cpf, Senha, " ", "O nome do usuário é obrigatório.")]
        public async Task CadastrarAsync_ComErroDeValidacao_LancaDomainExceptionSemPersistir(
            string login, string documento, string senha, string nome, string mensagem)
        {
            var ex = await Assert.ThrowsAsync<DomainException>(() =>
                _service.CadastrarAsync(CriarModelo(login, documento, senha, nome)));

            Assert.Equal(mensagem, ex.Message);
            _repositorioMock.Verify(r => r.AddAsync(It.IsAny<Usuario>()), Times.Never);
        }

        [Fact]
        public async Task CadastrarAsync_ComSenhaAcimaDe72BytesUtf8_NaoPersiste()
        {
            var senha = new string('ã', 37);

            await Assert.ThrowsAsync<DomainException>(() => _service.CadastrarAsync(CriarModelo(senha: senha)));

            _repositorioMock.Verify(r => r.AddAsync(It.IsAny<Usuario>()), Times.Never);
        }
    }
}
