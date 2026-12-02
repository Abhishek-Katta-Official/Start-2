using Matrimony.Profile.Domain.Values;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Profile.Api.Helpers;

public sealed record ProfileTarget(Func<HttpContext, ProfileCommand> Read)
{
    public Guid MemberUserId(HttpContext http) => Read(http).MemberUserId;
}
