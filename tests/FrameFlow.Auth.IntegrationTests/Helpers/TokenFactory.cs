using FrameFlow.Auth.IntegrationTests.Fixtures;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FrameFlow.Auth.IntegrationTests.Helpers
{
    public static class TokenFactory
    {
        public static string CriarValido(Guid subject) =>
            Criar(subject, AuthApiFactory.SecretKey, AuthApiFactory.Issuer, AuthApiFactory.Audience, DateTime.UtcNow.AddMinutes(10));

        public static string CriarExpirado(Guid subject) =>
            Criar(subject, AuthApiFactory.SecretKey, AuthApiFactory.Issuer, AuthApiFactory.Audience, DateTime.UtcNow.AddMinutes(-5));

        public static string CriarComAssinaturaInvalida(Guid subject) =>
            Criar(subject, "outra-chave-totalmente-diferente-32-bytes", AuthApiFactory.Issuer, AuthApiFactory.Audience, DateTime.UtcNow.AddMinutes(10));

        public static string CriarComEmissorInvalido(Guid subject) =>
            Criar(subject, AuthApiFactory.SecretKey, "emissor-invalido", AuthApiFactory.Audience, DateTime.UtcNow.AddMinutes(10));

        public static string CriarComAudienciaInvalida(Guid subject) =>
            Criar(subject, AuthApiFactory.SecretKey, AuthApiFactory.Issuer, "audiencia-invalida", DateTime.UtcNow.AddMinutes(10));

        private static string Criar(Guid subject, string secretKey, string issuer, string audience, DateTime expires)
        {
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, subject.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, "usuario@exemplo.com"),
                },
                notBefore: expires.AddMinutes(-10),
                expires: expires,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                    SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
