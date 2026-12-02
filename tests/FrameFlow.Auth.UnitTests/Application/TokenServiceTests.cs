using FrameFlow.Auth.Application.Services.Usuarios;
using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FrameFlow.Auth.UnitTests.Application
{
    public class TokenServiceTests
    {
        private const string SecretKey = "chave-de-teste-com-no-minimo-32-bytes!!";
        private const string Issuer = "FrameFlow.Auth";
        private const string Audience = "FrameFlow.Auth";

        private static readonly Guid UniqueCode = Guid.NewGuid();

        private static TokenService CriarServico(string? secretKey = SecretKey, string? expirationMinutes = null)
        {
            var valores = new Dictionary<string, string?>
            {
                ["Jwt:SecretKey"] = secretKey,
                ["Jwt:Issuer"] = Issuer,
                ["Jwt:Audience"] = Audience,
                ["Jwt:ExpirationMinutes"] = expirationMinutes,
            };

            var configuration = new ConfigurationBuilder().AddInMemoryCollection(valores).Build();

            return new TokenService(configuration);
        }

        private static UsuarioModel CriarUsuario() => new()
        {
            UniqueCode = UniqueCode,
            Nome = "Maria",
            Login = "usuario@exemplo.com",
            Documento = "11144477735",
        };

        private static TokenValidationParameters CriarParametrosValidacao() => new()
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,
            ValidateAudience = true,
            ValidAudience = Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)),
            ClockSkew = TimeSpan.Zero,
        };

        [Fact]
        public void GerarToken_RetornaTokenBearerComExpiracaoPadraoDe60Minutos()
        {
            var resultado = CriarServico().GerarToken(CriarUsuario());

            Assert.False(string.IsNullOrWhiteSpace(resultado.AccessToken));
            Assert.Equal("Bearer", resultado.TokenType);
            Assert.Equal(3600, resultado.ExpiresIn);
        }

        [Fact]
        public void GerarToken_AssinaComHmacSha256EValidaAssinatura()
        {
            var resultado = CriarServico().GerarToken(CriarUsuario());

            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(resultado.AccessToken, CriarParametrosValidacao(), out var securityToken);

            var jwt = Assert.IsType<JwtSecurityToken>(securityToken);
            Assert.Equal(SecurityAlgorithms.HmacSha256, jwt.Header.Alg);
            Assert.NotNull(principal);
        }

        [Fact]
        public void GerarToken_AssinaturaInvalida_NaoEValida()
        {
            var resultado = CriarServico().GerarToken(CriarUsuario());

            var parametros = CriarParametrosValidacao();
            parametros.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("outra-chave-totalmente-diferente-32b"));

            Assert.ThrowsAny<SecurityTokenException>(() =>
                new JwtSecurityTokenHandler().ValidateToken(resultado.AccessToken, parametros, out _));
        }

        [Fact]
        public void GerarToken_ContemClaimsEsperadasSemDadosSensiveis()
        {
            var resultado = CriarServico().GerarToken(CriarUsuario());

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(resultado.AccessToken);

            Assert.Equal(UniqueCode.ToString(), jwt.Subject);
            Assert.Equal("usuario@exemplo.com", jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value);
            Assert.False(string.IsNullOrWhiteSpace(jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti).Value));
            Assert.NotNull(jwt.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Iat));
            Assert.DoesNotContain(jwt.Claims, c => c.Value == "11144477735");
            Assert.DoesNotContain(jwt.Claims, c => c.Type == "senha" || c.Type == "documento" || c.Value.StartsWith("$2"));
        }

        [Fact]
        public void GerarToken_GeraJtiUnicoPorToken()
        {
            var servico = CriarServico();

            var jwt1 = new JwtSecurityTokenHandler().ReadJwtToken(servico.GerarToken(CriarUsuario()).AccessToken);
            var jwt2 = new JwtSecurityTokenHandler().ReadJwtToken(servico.GerarToken(CriarUsuario()).AccessToken);

            Assert.NotEqual(
                jwt1.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti).Value,
                jwt2.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti).Value);
        }

        [Fact]
        public void GerarToken_ExpiracaoRespeitaConfiguracao()
        {
            var resultado = CriarServico(expirationMinutes: "15").GerarToken(CriarUsuario());

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(resultado.AccessToken);

            Assert.Equal(900, resultado.ExpiresIn);
            Assert.InRange(jwt.ValidTo, DateTime.UtcNow.AddMinutes(14), DateTime.UtcNow.AddMinutes(16));
        }

        [Fact]
        public void GerarToken_TokenExpirado_NaoEValida()
        {
            var jwt = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                claims: new[] { new Claim(JwtRegisteredClaimNames.Sub, UniqueCode.ToString()) },
                notBefore: DateTime.UtcNow.AddHours(-2),
                expires: DateTime.UtcNow.AddHours(-1),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey)),
                    SecurityAlgorithms.HmacSha256)));

            Assert.ThrowsAny<SecurityTokenException>(() =>
                new JwtSecurityTokenHandler().ValidateToken(jwt, CriarParametrosValidacao(), out _));
        }

        [Fact]
        public void GerarToken_SemSecretKey_LancaInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => CriarServico(secretKey: null).GerarToken(CriarUsuario()));
        }

        [Fact]
        public void GerarToken_SecretKeyMenorQue256Bits_LancaInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => CriarServico(secretKey: "curta").GerarToken(CriarUsuario()));
        }
    }
}
