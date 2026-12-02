using Microsoft.Extensions.Logging;
using System.Diagnostics.CodeAnalysis;

namespace FrameFlow.Auth.Application.Services.Base
{
    [ExcludeFromCodeCoverage]
    public abstract class ServiceBase<T>
    {
        protected readonly ILogger<T> _logger;

        public ServiceBase(ILogger<T> logger)
        {
            _logger = logger;
        }
    }
}
