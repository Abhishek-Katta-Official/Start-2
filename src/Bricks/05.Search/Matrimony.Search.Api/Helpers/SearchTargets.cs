using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Search.Api.Helpers;

public static class SearchTargets
{
    public const string MemberRouteValue = "memberUserId";

    public static readonly SearchTargetReader Mine = new(http => SearchTarget.Mine(http.User.ReadUserId()));

    public static readonly SearchTargetReader Member = new(http =>
        SearchTarget.Member(http.User.ReadUserId(), Guid.Parse(Convert.ToString(http.GetRouteValue(MemberRouteValue))!), http.User.IsStaff()));

    public static readonly SearchTargetReader Staff = new(http => SearchTarget.Staff(http.User.ReadUserId()));
}
