using FrameFlow.Auth.Application.Interfaces.Services;
using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FrameFlow.Auth.Application.Services.Usuarios
{
    public class TokenService : ITokenService
    {
        private const int ExpirationMinutesPadrao = 60;
        private const int TamanhoMinimoChaveBytes = 32;

        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public TokenUsuarioModel GerarToken(UsuarioModel usuario)
        {
            var jwtSettings = _configuration.GetSection("Jwt");

            var secretKey = jwtSettings["SecretKey"];
            if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < TamanhoMinimoChaveBytes)
                throw new InvalidOperationException("A configuração Jwt:SecretKey é obrigatória e deve ter pelo menos 256 bits (32 bytes).");

            var expirationMinutes = int.TryParse(jwtSettings["ExpirationMinutes"], out var parsedExpirationMinutes)
                ? parsedExpirationMinutes
                : ExpirationMinutesPadrao;

            var agora = DateTime.UtcNow;

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.UniqueCode.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Login),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, EpochTime.GetIntDate(agora).ToString(), ClaimValueTypes.Integer64),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: agora.AddMinutes(expirationMinutes),
                signingCredentials: credentials
            );

            return new TokenUsuarioModel
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                TokenType = "Bearer",
                ExpiresIn = expirationMinutes * 60,
            };
        }
    }
}
