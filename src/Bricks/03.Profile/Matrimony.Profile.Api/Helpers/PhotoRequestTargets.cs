using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Helpers;

public static class PhotoRequestTargets
{
    public static readonly Func<HttpContext, PhotoRequestActor> Mine = http => PhotoRequestActor.Self(http.User.ReadUserId());

    public static readonly Func<HttpContext, PhotoRequestActor> Member = http =>
        new PhotoRequestActor(Guid.Parse(Convert.ToString(http.GetRouteValue(ProfileTargets.MemberRouteValue))!), http.User.ReadUserId());
}
