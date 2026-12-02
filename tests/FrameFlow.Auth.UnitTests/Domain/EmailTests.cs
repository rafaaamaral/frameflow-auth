using FrameFlow.Auth.Domain.Exceptions;
using FrameFlow.Auth.Domain.Shared.ValuesObjects;

namespace FrameFlow.Auth.UnitTests.Domain
{
    public class EmailTests
    {
        [Fact]
        public void Criar_ComEmailValido_DefineValor()
        {
            var email = new Email("usuario@exemplo.com");

            Assert.Equal("usuario@exemplo.com", email.Valor);
            Assert.Equal("usuario@exemplo.com", email.ToString());
        }

        [Theory]
        [InlineData("usuario.exemplo.com")]
        [InlineData("@exemplo.com")]
        [InlineData("usuario@")]
        [InlineData("Nome <usuario@exemplo.com>")]
        public void Criar_ComEmailInvalido_LancaDomainException(string valor)
        {
            var ex = Assert.Throws<DomainException>(() => new Email(valor));

            Assert.Equal("Email inválido.", ex.Message);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Criar_ComEmailVazio_LancaDomainException(string? valor)
        {
            var ex = Assert.Throws<DomainException>(() => new Email(valor!));

            Assert.Equal("Email obrigatório.", ex.Message);
        }
    }
}
