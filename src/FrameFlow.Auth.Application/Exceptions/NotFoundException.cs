using System;
using System.Diagnostics.CodeAnalysis;

namespace FrameFlow.Auth.Application.Exceptions
{
    [ExcludeFromCodeCoverage]
    public class NotFoundException : Exception
    {
        public NotFoundException(string name, object key)
            : base($"{name} ({key}) não foi encontrado.")
        {
        }
    }
}
