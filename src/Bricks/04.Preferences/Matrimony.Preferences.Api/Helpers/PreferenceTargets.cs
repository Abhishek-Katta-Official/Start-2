using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Preferences.Api.Helpers;

public static class PreferenceTargets
{
    public const string MemberRouteValue = "memberUserId";

    public static readonly PreferenceTarget Mine = new(http =>
        new PreferenceCommand(http.User.ReadUserId(), new PreferenceActor(http.User.ReadUserId(), PreferenceChangeSource.Member), http.ReadExpectedRevision()));

    public static readonly PreferenceTarget Member = new(http => ReadMember(http, Guid.Parse(Convert.ToString(http.GetRouteValue(MemberRouteValue))!)));

    private static PreferenceCommand ReadMember(HttpContext http, Guid memberUserId) =>
        new(memberUserId, new PreferenceActor(http.User.ReadUserId(), ReadSource(http, memberUserId)), http.ReadExpectedRevision());

    private static PreferenceChangeSource ReadSource(HttpContext http, Guid memberUserId) =>
        http.User.ReadUserId() == memberUserId ? PreferenceChangeSource.Member : http.User.IsStaff() ? PreferenceChangeSource.Staff : PreferenceChangeSource.Delegate;
}
