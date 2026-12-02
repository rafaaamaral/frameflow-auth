using FrameFlow.Auth.Application.Exceptions;
using FrameFlow.Auth.Application.Interfaces.Repositories;
using FrameFlow.Auth.Application.Interfaces.Services;
using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using FrameFlow.Auth.Domain.Aggregates.Usuarios;
using System;
using System.Collections.Generic;
using System.Text;

namespace FrameFlow.Auth.Application.Services.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }
        public async Task<UsuarioModel> ObterPorEmailAsync(string email)
        {
            var usuario = await _usuarioRepository.ObterPorEmailAsync(email);

            if (usuario == null)
                throw new NotFoundException("Usuário", email);

            return new UsuarioModel
            {
                UniqueCode = usuario.UniqueCode,
                Nome = usuario.Nome,
                Login = usuario.Login.Valor,
                Documento = usuario.Documento.Valor,
                Senha = usuario.Senha,
            };
        }

        public async Task<UsuarioCadastradoModel> CadastrarAsync(CadastrarUsuarioModel model)
        {
            var usuario = Usuario.Criar(Guid.NewGuid(), model.Nome, model.Login.Trim().ToLowerInvariant(), model.Documento, model.Senha);

            if (await _usuarioRepository.ExistsAsync(u => u.Login.Valor == usuario.Login.Valor))
                throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");

            if (await _usuarioRepository.ExistsAsync(u => u.Documento.Valor == usuario.Documento.Valor))
                throw new ConflictException("Já existe um usuário cadastrado com este documento.");

            await _usuarioRepository.AddAsync(usuario);

            return new UsuarioCadastradoModel
            {
                UniqueCode = usuario.UniqueCode,
                Nome = usuario.Nome,
                Login = usuario.Login.Valor,
                Documento = usuario.Documento.Valor,
            };
        }
    }
}
