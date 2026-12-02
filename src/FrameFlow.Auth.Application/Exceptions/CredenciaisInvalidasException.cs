using System;
using System.Diagnostics.CodeAnalysis;

namespace FrameFlow.Auth.Application.Exceptions
{
    [ExcludeFromCodeCoverage]
    public class CredenciaisInvalidasException : Exception
    {
        public CredenciaisInvalidasException() : base("E-mail ou senha inválidos.")
        {
        }
    }
}
