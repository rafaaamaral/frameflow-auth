using FrameFlow.Auth.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FrameFlow.Auth.Domain.Shared.ValuesObjects
{
    public class Email
    {
        public string Valor { get; private set; }

        public Email(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new DomainException("Email obrigatório.");
            if (!EhEmailValido(valor))
                throw new DomainException("Email inválido.");
            Valor = valor;
        }

        public override string ToString() => Valor;

        private static string Limpar(string valor)
            => new string(valor.Where(char.IsDigit).ToArray());

        private static bool EhEmailValido(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
