using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Interest.Api.Helpers;

public static class InterestTargets
{
    public const string MemberRouteValue = "memberUserId";

    public static readonly InterestTarget Mine = new(http => InterestActor.Self(http.User.ReadUserId()));

    public static readonly InterestTarget Member = new(http => ReadMember(http, Guid.Parse(Convert.ToString(http.GetRouteValue(MemberRouteValue))!)));

    private static InterestActor ReadMember(HttpContext http, Guid memberUserId) =>
        new(http.User.ReadUserId(), memberUserId, ReadSource(http, memberUserId));

    private static InterestSource ReadSource(HttpContext http, Guid memberUserId) =>
        http.User.ReadUserId() == memberUserId ? InterestSource.Self : http.User.IsStaff() ? InterestSource.Matchmaker : InterestSource.Family;
}
