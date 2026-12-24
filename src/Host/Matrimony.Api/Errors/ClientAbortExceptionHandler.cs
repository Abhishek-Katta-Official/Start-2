using Microsoft.AspNetCore.Diagnostics;

namespace Matrimony.Api.Errors;

public sealed class ClientAbortExceptionHandler : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var isAborted = httpContext.RequestAborted.IsCancellationRequested;
        if (isAborted) httpContext.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
        return ValueTask.FromResult(isAborted);
    }
}
