using FrameFlow.Auth.Application.Exceptions;
using FrameFlow.Auth.Application.Interfaces.Repositories;
using FrameFlow.Auth.Application.Interfaces.Services;
using FrameFlow.Auth.Application.Services.Usuarios.DTOs;
using FrameFlow.Auth.Domain.Aggregates.Usuarios;
using FrameFlow.Auth.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FrameFlow.Auth.Application.Services.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ITokenService _tokenService;

        public UsuarioService(IUsuarioRepository usuarioRepository, ITokenService tokenService)
        {
            _usuarioRepository = usuarioRepository;
            _tokenService = tokenService;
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
            };
        }

        public async Task<UsuarioModel> ObterPorUniqueCodeAsync(Guid uniqueCode)
        {
            var usuario = await _usuarioRepository.GetByUniqueCodeAsync(uniqueCode);

            if (usuario == null)
                throw new NotFoundException("Usuário", uniqueCode.ToString());

            return new UsuarioModel
            {
                UniqueCode = usuario.UniqueCode,
                Nome = usuario.Nome,
                Login = usuario.Login.Valor,
                Documento = usuario.Documento.Valor,
            };
        }

        public async Task<TokenUsuarioModel> AutenticarAsync(AutenticarUsuarioModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Login) || string.IsNullOrWhiteSpace(model.Senha))
                throw new DomainException("E-mail e senha são obrigatórios.");

            var email = model.Login.Trim().ToLowerInvariant();

            var usuario = await _usuarioRepository.ObterPorEmailAsync(email);

            if (usuario == null || !usuario.Ativo || !BCrypt.Net.BCrypt.Verify(model.Senha, usuario.Senha))
                throw new CredenciaisInvalidasException();

            return _tokenService.GerarToken(new UsuarioModel
            {
                UniqueCode = usuario.UniqueCode,
                Nome = usuario.Nome,
                Login = usuario.Login.Valor,
                Documento = usuario.Documento.Valor,
            });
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
