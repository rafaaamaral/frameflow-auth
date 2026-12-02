using FrameFlow.Auth.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FrameFlow.Auth.Infrastructure.Services
{
    [ExcludeFromCodeCoverage]
    public class UsuarioLogadoService : IUsuarioLogadoService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuarioLogadoService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? Usuario => _httpContextAccessor.HttpContext?.User;

        public Guid? UniqueCode =>
            Guid.TryParse(Usuario?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var uniqueCode) ? uniqueCode : null;

        public string? Nome => null;
        public string? Email => Usuario?.FindFirst(JwtRegisteredClaimNames.Email)?.Value;
        public string? Perfil => null;
    }
}
