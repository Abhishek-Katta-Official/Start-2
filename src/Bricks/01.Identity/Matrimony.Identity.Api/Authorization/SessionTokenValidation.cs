using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Api.Authorization;

public static class SessionTokenValidation
{
    public static async Task ValidateAsync(TokenValidatedContext context)
    {
        var validator = context.HttpContext.RequestServices.GetRequiredService<ISessionValidator>();
        var userId = Guid.TryParse(context.Principal?.FindFirst(ClaimsPrincipalReader.UserIdClaim)?.Value, out var id) ? id : Guid.Empty;
        var sessionId = context.Principal?.ReadSessionId();
        if (sessionId is null || !await validator.IsActiveAsync(userId, sessionId.Value, context.HttpContext.RequestAborted)) context.Fail("The session has ended.");
    }
}
