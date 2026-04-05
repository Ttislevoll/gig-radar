using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace gigradar.Exceptions;

internal sealed class RequestExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<RequestExceptionHandler> logger
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not AppExceptions.BadRequestException)
        {
            return false;
        }

        var pd = new ProblemDetails
        {
            Type = exception.GetType().Name,
            Title = "An error occurred",
            Detail = exception.Message,
        };
        
        if (exception is AppExceptions.BadRequestException bre)
        {
            pd.Extensions.Add("errors", bre.Errors);
        }

        var context = new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = pd
        };

        return await problemDetailsService.TryWriteAsync(context);
    }
}