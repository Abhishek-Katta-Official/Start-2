using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Helpers;

public static class ProfileTargets
{
    public const string MemberRouteValue = "memberUserId";

    public static readonly ProfileTarget Mine = new(http =>
        new ProfileCommand(http.User.ReadUserId(), new ProfileActor(http.User.ReadUserId(), ProfileEditor.Member), http.ReadExpectedVersion()));

    public static readonly ProfileTarget Member = new(http =>
        new ProfileCommand(Guid.Parse(Convert.ToString(http.GetRouteValue(MemberRouteValue))!), new ProfileActor(http.User.ReadUserId(), http.User.IsStaff() ? ProfileEditor.Staff : ProfileEditor.Delegate), http.ReadExpectedVersion()));
}
