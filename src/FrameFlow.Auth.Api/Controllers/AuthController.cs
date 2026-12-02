using FrameFlow.Auth.Application.Interfaces.Services;
using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FrameFlow.Auth.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AuthController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(UsuarioCadastradoModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register([FromBody] CadastrarUsuarioModel model)
        {
            var usuario = await _usuarioService.CadastrarAsync(model);

            return StatusCode(StatusCodes.Status201Created, usuario);
        }
    }
}
