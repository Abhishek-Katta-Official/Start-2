using Matrimony.SharedKernel;

namespace Matrimony.Api.Security;

public sealed class HttpUserContext(IHttpContextAccessor accessor) : IUserContext
{
    public string UserId =>
        accessor.HttpContext?.User.FindFirst(ClaimsPrincipalReader.UserIdClaim)?.Value ?? "system";
}
