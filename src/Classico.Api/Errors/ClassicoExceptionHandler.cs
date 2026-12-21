using Classico.Application.Common;
using Classico.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Classico.Api.Errors;

public sealed class ClassicoExceptionHandler : IExceptionHandler
{
    // 🏷️
    private readonly IProblemDetailsService _problemDetailsService;

    // 🏗️
    public ClassicoExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        int? status = exception switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            DomainException => StatusCodes.Status422UnprocessableEntity,
            SourceUnavailableException => StatusCodes.Status503ServiceUnavailable,
            _ => null,
        };

        if (status is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = status.Value;

        return await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails { Status = status, Detail = exception.Message },
            }
        );
    }
}
