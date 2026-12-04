using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceVersionMapper
{
    public static PreferenceVersionResponse MapToResponse(this PreferenceVersion version, int? currentVersionNumber) =>
        new(version.VersionNumber, version.ChangeType.ToString(), version.ChangeSummary, version.Status.ToString(), version.PublishedOn, version.PublishedByUserId, version.Criteria.Count, version.VersionNumber == currentVersionNumber);

    public static PreferenceVersionDetailResponse MapToDetail(this PreferenceVersion version, int? currentVersionNumber, bool redact) =>
        new(version.MapToResponse(currentVersionNumber), version.Criteria.MapToResponses(redact), version.Criteria.MapToSummaryLines(redact));
}
