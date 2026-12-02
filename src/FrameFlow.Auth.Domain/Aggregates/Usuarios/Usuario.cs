using FrameFlow.Auth.Domain.Common.Entities;
using FrameFlow.Auth.Domain.Exceptions;
using FrameFlow.Auth.Domain.Shared.ValuesObjects;
using System.Text;

namespace FrameFlow.Auth.Domain.Aggregates.Usuarios
{
    public class Usuario : Audit
    {
        public string Nome { get; set; } = string.Empty;
        public Email Login { get; set; }
        public Documento Documento { get; set; }
        public string Senha { get; set; } = string.Empty;
        public Usuario() { }

        public static Usuario Criar(Guid uniqueCode, string nome, string login, string documento, string senha)
        {
            ValidarSenha(senha);

            var usuario = new Usuario
            {
                UniqueCode = uniqueCode,
                Nome = nome,
                Login = new Email(login),
                Documento = new Documento(documento),
                Senha = BCrypt.Net.BCrypt.HashPassword(senha),
            };
            usuario.Validar();
            return usuario;
        }

        private static void ValidarSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
                throw new DomainException("A senha é obrigatória.");
            if (senha.Length < 8)
                throw new DomainException("A senha deve ter no mínimo 8 caracteres.");
            if (Encoding.UTF8.GetByteCount(senha) > 72)
                throw new DomainException("A senha deve ter no máximo 72 bytes em UTF-8.");
        }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new DomainException("O nome do usuário é obrigatório.");
            if (string.IsNullOrWhiteSpace(Login.ToString()))
                throw new DomainException("O login do usuário é obrigatório.");

        }
    }
}
