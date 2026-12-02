using FrameFlow.Auth.Domain.Exceptions;
using FrameFlow.Auth.Domain.Shared.ValuesObjects;

namespace FrameFlow.Auth.UnitTests.Domain
{
    public class DocumentoTests
    {
        [Theory]
        [InlineData("111.444.777-35", "11144477735")]
        [InlineData("11144477735", "11144477735")]
        [InlineData("11.222.333/0001-81", "11222333000181")]
        [InlineData("11222333000181", "11222333000181")]
        public void Criar_ComCpfOuCnpjValido_NormalizaParaSomenteDigitos(string valor, string esperado)
        {
            var documento = new Documento(valor);

            Assert.Equal(esperado, documento.Valor);
            Assert.Equal(esperado, documento.ToString());
        }

        [Theory]
        [InlineData("11144477736")]
        [InlineData("11111111111")]
        [InlineData("123")]
        [InlineData("11222333000182")]
        [InlineData("11111111111111")]
        public void Criar_ComDocumentoInvalido_LancaDomainException(string valor)
        {
            var ex = Assert.Throws<DomainException>(() => new Documento(valor));

            Assert.Equal("Documento inválido.", ex.Message);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Criar_ComDocumentoVazio_LancaDomainException(string? valor)
        {
            var ex = Assert.Throws<DomainException>(() => new Documento(valor!));

            Assert.Equal("Documento obrigatório.", ex.Message);
        }
    }
}
