using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.PrivacySafety.Api.Endpoints;

public static class PrivacyPreferenceEndpoints
{
    public static RouteGroupBuilder MapPrivacyPreferenceEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/preferences", (ClaimsPrincipal user, IPrivacyPreferenceService service, CancellationToken cancellationToken) =>
            service.ReadAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapPut("/preferences", (UpdatePrivacyPreferencesRequest request, ClaimsPrincipal user, IPrivacyPreferenceService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        return group;
    }
}
