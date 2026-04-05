using System.Security.Claims;
using Serilog.Context;

namespace gigradar.Middleware;

public class RequestLogContextMiddleware(RequestDelegate next, ILogger<RequestLogContextMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)

    {
        var userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? context.User?.FindFirst("sub")?.Value;

        var email = context.User?.FindFirst(ClaimTypes.Email)?.Value
                    ?? context.User?.FindFirst("email")?.Value;

        var traceId = context.TraceIdentifier;
        var path = context.Request.Path;
        var method = context.Request.Method;


        logger.LogInformation(
            "Starting {Method} {Path} | TraceId: {TraceId} | UserId: {UserId} | Email: {Email}",
            method, path, traceId, userId ?? "anonymous", email ?? "anonymous");

        using (LogContext.PushProperty("UserId", userId ?? "anonymous"))
        using (LogContext.PushProperty("Email", email ?? "anonymous"))
        using (LogContext.PushProperty("TraceId", traceId))
        {
            try
            {
                await next(context);

                logger.LogInformation(
                    "Completed {Method} {Path} | Status: {StatusCode} | TraceId: {TraceId}",
                    method, path, context.Response.StatusCode, traceId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Failed {Method} {Path} | TraceId: {TraceId} | UserId: {UserId}",
                    method, path, traceId, userId ?? "anonymous");
                throw;
            }
        }
    }
}