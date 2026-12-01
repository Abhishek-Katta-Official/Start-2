using System.Security.Claims;

namespace Matrimony.SharedKernel;

public static class ClaimsPrincipalReader
{
    public const string UserIdClaim = "sub";

    public const string RoleClaim = "role";

    public const string PhoneClaim = "phone_number";

    public const string SessionClaim = "sid";

    public static Guid? ReadSessionId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirst(SessionClaim)?.Value, out var sessionId) ? sessionId : null;

    public static Guid ReadUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(UserIdClaim)?.Value ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(value, out var userId)
            ? userId
            : throw new BusinessRuleException("auth.missing_user", "The request is not signed in.");
    }

    public static string ReadRole(this ClaimsPrincipal principal) =>
        principal.FindFirst(RoleClaim)?.Value ?? principal.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;

    public static bool IsStaff(this ClaimsPrincipal principal) => MatrimonyRoles.Staff.Contains(principal.ReadRole());
}
