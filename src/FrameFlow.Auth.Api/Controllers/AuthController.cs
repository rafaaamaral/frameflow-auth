using FrameFlow.Auth.Application.Common.Interfaces;
using FrameFlow.Auth.Application.Interfaces.Services;
using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FrameFlow.Auth.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IUsuarioLogadoService _usuarioLogadoService;

        public AuthController(IUsuarioService usuarioService, IUsuarioLogadoService usuarioLogadoService)
        {
            _usuarioService = usuarioService;
            _usuarioLogadoService = usuarioLogadoService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        [ProducesResponseType(typeof(UsuarioCadastradoModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register([FromBody] CadastrarUsuarioModel model)
        {
            var usuario = await _usuarioService.CadastrarAsync(model);

            return StatusCode(StatusCodes.Status201Created, usuario);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(typeof(TokenUsuarioModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] AutenticarUsuarioModel model)
        {
            var token = await _usuarioService.AutenticarAsync(model);

            return Ok(token);
        }

        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(typeof(UsuarioModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Me()
        {
            var uniqueCode = _usuarioLogadoService.UniqueCode;
            if (uniqueCode is null)
                return Unauthorized();

            var usuario = await _usuarioService.ObterPorUniqueCodeAsync(uniqueCode.Value);

            return Ok(usuario);
        }
    }
}
