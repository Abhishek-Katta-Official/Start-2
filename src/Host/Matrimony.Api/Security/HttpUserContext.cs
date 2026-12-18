using Matrimony.SharedKernel;

namespace Matrimony.Api.Security;

public sealed class HttpUserContext(IHttpContextAccessor accessor, IServiceProvider services) : IUserContext
{
    public string UserId => ReadRequestUserId() ?? "system";

    private string? ReadRequestUserId() =>
        accessor.HttpContext is { } context && ReferenceEquals(context.RequestServices, services)
            ? context.User.FindFirst(ClaimsPrincipalReader.UserIdClaim)?.Value
            : null;
}
