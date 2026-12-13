using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class PhotoAccessRequestMapper
{
    public static PhotoAccessRequestResponse MapToResponse(this PhotoAccessRequest request, PhotoRequestDirection direction, MemberProfile? counterpart, DateOnly today) =>
        new(
            request.Id,
            request.ProfileId,
            request.OwnerUserId,
            request.RequesterUserId,
            direction.ToString(),
            PhotoAccessRequestLifecycle.ReportFor(request.Status, direction).ToString(),
            request.RequestedOn,
            request.DecidedOn,
            PhotoAccessRequestLifecycle.StartsCooldown(request.Status) && request.DecidedOn is { } decidedOn ? PhotoAccessRequestPolicy.NextAllowedOn(decidedOn) : null,
            counterpart?.MapToCounterpart(today));

    public static IReadOnlyList<PhotoAccessRequestResponse> MapToResponses(this IReadOnlyList<PhotoAccessRequest> requests, PhotoRequestDirection direction, IReadOnlyDictionary<Guid, MemberProfile> visibleCounterparts, DateOnly today) =>
        requests.Select(request => request.MapToResponse(direction, visibleCounterparts.GetValueOrDefault(request.CounterpartOf(direction)), today)).ToList();

    private static PhotoRequestCounterpartResponse MapToCounterpart(this MemberProfile profile, DateOnly today) =>
        new(profile.Id, profile.ProfileNumber, profile.Basic.DisplayName ?? profile.Basic.FormatDisplayName(), profile.Basic.FormatInitials(), profile.CalculateAge(today), profile.Personal.Headline);
}
