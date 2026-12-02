using FrameFlow.Auth.Domain.Aggregates.Usuarios;
using FrameFlow.Auth.Domain.Exceptions;

namespace FrameFlow.Auth.UnitTests.Domain
{
    public class UsuarioTests
    {
        private const string Senha = "Senha@123";
        private const string Cpf = "11144477735";

        [Fact]
        public void Criar_ComDadosValidos_RetornaUsuarioComDadosInformados()
        {
            var uniqueCode = Guid.NewGuid();

            var usuario = Usuario.Criar(uniqueCode, "Maria", "maria@exemplo.com", Cpf, Senha);

            Assert.Equal(uniqueCode, usuario.UniqueCode);
            Assert.Equal("Maria", usuario.Nome);
            Assert.Equal("maria@exemplo.com", usuario.Login.Valor);
            Assert.Equal(Cpf, usuario.Documento.Valor);
        }

        [Fact]
        public void Criar_ComNomeVazio_LancaDomainException()
        {
            var ex = Assert.Throws<DomainException>(() =>
                Usuario.Criar(Guid.NewGuid(), " ", "maria@exemplo.com", Cpf, Senha));

            Assert.Equal("O nome do usuário é obrigatório.", ex.Message);
        }

        [Fact]
        public void Criar_ComEmailInvalido_LancaDomainException()
        {
            var ex = Assert.Throws<DomainException>(() =>
                Usuario.Criar(Guid.NewGuid(), "Maria", "maria.exemplo.com", Cpf, Senha));

            Assert.Equal("Email inválido.", ex.Message);
        }

        [Fact]
        public void Criar_ComDocumentoInvalido_LancaDomainException()
        {
            var ex = Assert.Throws<DomainException>(() =>
                Usuario.Criar(Guid.NewGuid(), "Maria", "maria@exemplo.com", "11144477736", Senha));

            Assert.Equal("Documento inválido.", ex.Message);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Criar_ComSenhaVazia_LancaDomainException(string? senha)
        {
            var ex = Assert.Throws<DomainException>(() =>
                Usuario.Criar(Guid.NewGuid(), "Maria", "maria@exemplo.com", Cpf, senha!));

            Assert.Equal("A senha é obrigatória.", ex.Message);
        }

        [Fact]
        public void Criar_ComSenhaComMenosDe8Caracteres_LancaDomainException()
        {
            var ex = Assert.Throws<DomainException>(() =>
                Usuario.Criar(Guid.NewGuid(), "Maria", "maria@exemplo.com", Cpf, "Abc@12"));

            Assert.Equal("A senha deve ter no mínimo 8 caracteres.", ex.Message);
        }

        [Fact]
        public void Criar_ComSenhaAcimaDe72BytesUtf8_LancaDomainException()
        {
            var senha = new string('ã', 37);

            var ex = Assert.Throws<DomainException>(() =>
                Usuario.Criar(Guid.NewGuid(), "Maria", "maria@exemplo.com", Cpf, senha));

            Assert.Equal("A senha deve ter no máximo 72 bytes em UTF-8.", ex.Message);
        }

        [Fact]
        public void Criar_ComSenhaDeExatamente72BytesUtf8_NaoLanca()
        {
            var senha = new string('ã', 36);

            var usuario = Usuario.Criar(Guid.NewGuid(), "Maria", "maria@exemplo.com", Cpf, senha);

            Assert.True(BCrypt.Net.BCrypt.Verify(senha, usuario.Senha));
        }

        [Fact]
        public void Criar_GeraHashBCrypt()
        {
            var usuario = Usuario.Criar(Guid.NewGuid(), "Maria", "maria@exemplo.com", Cpf, Senha);

            Assert.StartsWith("$2", usuario.Senha);
            Assert.Equal(60, usuario.Senha.Length);
        }

        [Fact]
        public void Criar_VerificaSenhaOriginalComBCrypt()
        {
            var usuario = Usuario.Criar(Guid.NewGuid(), "Maria", "maria@exemplo.com", Cpf, Senha);

            Assert.True(BCrypt.Net.BCrypt.Verify(Senha, usuario.Senha));
            Assert.False(BCrypt.Net.BCrypt.Verify("Outra@123", usuario.Senha));
        }

        [Fact]
        public void Criar_NaoArmazenaSenhaEmTextoPuro()
        {
            var usuario = Usuario.Criar(Guid.NewGuid(), "Maria", "maria@exemplo.com", Cpf, Senha);

            Assert.NotEqual(Senha, usuario.Senha);
            Assert.DoesNotContain(Senha, usuario.Senha);
        }
    }
}
