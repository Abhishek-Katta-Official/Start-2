using System.Security.Claims;
using Matrimony.SharedKernel;

namespace Matrimony.Integrations.Tests.Realtime;

public static class RealtimePrincipals
{
    public static ClaimsPrincipal WithSubject(string subject) =>
        new(new ClaimsIdentity([new Claim(ClaimsPrincipalReader.UserIdClaim, subject)], "Bearer"));

    public static ClaimsPrincipal Anonymous() => new(new ClaimsIdentity());
}
