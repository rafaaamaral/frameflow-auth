using System;
using System.Diagnostics.CodeAnalysis;

namespace FrameFlow.Auth.Application.Exceptions
{
    [ExcludeFromCodeCoverage]
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {
        }
    }
}
