using FrameFlow.Auth.Application.Exceptions;
using FrameFlow.Auth.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FrameFlow.Auth.Api.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                DomainException => (StatusCodes.Status400BadRequest, "Dados inválidos", exception.Message),
                ConflictException => (StatusCodes.Status409Conflict, "Conflito", exception.Message),
                CredenciaisInvalidasException => (StatusCodes.Status401Unauthorized, "Não autorizado", exception.Message),
                NotFoundException => (StatusCodes.Status404NotFound, "Não encontrado", exception.Message),
                DbUpdateException { InnerException: PostgresException { SqlState: "23505", ConstraintName: "IX_Usuario_Login" or "IX_Usuario_Documento" } } => (StatusCodes.Status409Conflict, "Conflito", "Já existe um usuário cadastrado com os dados informados."),
                _ => (0, string.Empty, string.Empty)
            };

            if (statusCode == 0)
                return false;

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            }, cancellationToken);

            return true;
        }
    }
}
