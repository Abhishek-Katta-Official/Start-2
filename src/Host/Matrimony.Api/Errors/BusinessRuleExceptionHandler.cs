using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Api.Errors;

public sealed class BusinessRuleExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not BusinessRuleException rule)
        {
            return false;
        }

        httpContext.Response.StatusCode = BusinessRuleStatusCodes.For(rule.Code);

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = httpContext.Response.StatusCode,
                Title = rule.Message,
                Type = rule.Code,
                Extensions =
                {
                    ["code"] = rule.Code,
                    ["details"] = rule.Details,
                },
            },
        });
    }
}
