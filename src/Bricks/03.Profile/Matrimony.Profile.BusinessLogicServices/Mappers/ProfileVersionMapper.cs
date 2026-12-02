using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileVersionMapper
{
    public static IReadOnlyList<ProfileVersionResponse> MapToResponses(this IEnumerable<ProfileVersion> versions, MemberProfile profile) =>
        versions
            .Select(version => new ProfileVersionResponse(version.VersionNumber, version.ChangeType.ToString(), version.ChangedSection, version.ChangeSummary, version.ChangedByUserId, version.ChangedOn, version.VersionNumber == profile.PublishedVersionNumber, version.VersionNumber == profile.VersionNumber))
            .ToList();
}
