using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FrameFlow.Auth.Application.Interfaces.Services
{
    public interface IUsuarioService
    {
        Task<UsuarioModel> ObterPorEmailAsync(string email);
        Task<UsuarioModel> ObterPorUniqueCodeAsync(Guid uniqueCode);
        Task<UsuarioCadastradoModel> CadastrarAsync(CadastrarUsuarioModel model);
        Task<TokenUsuarioModel> AutenticarAsync(AutenticarUsuarioModel model);
    }
}
