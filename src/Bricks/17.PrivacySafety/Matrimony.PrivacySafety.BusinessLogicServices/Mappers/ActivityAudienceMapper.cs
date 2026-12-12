using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class ActivityAudienceMapper
{
    public static ActivityAudience MapToActivityAudience(this AudienceVisibility visibility) =>
        visibility switch
        {
            AudienceVisibility.Everyone => ActivityAudience.Everyone,
            AudienceVisibility.Members => ActivityAudience.Members,
            AudienceVisibility.Connections => ActivityAudience.Connections,
            _ => ActivityAudience.Nobody,
        };

    public static IReadOnlyDictionary<Guid, ActivityAudience> MapToActivityAudiences(this IReadOnlyCollection<Guid> subjectUserIds, IReadOnlyDictionary<Guid, AudienceVisibility> storedVisibilities) =>
        subjectUserIds.Distinct().ToDictionary(
            subjectUserId => subjectUserId,
            subjectUserId => storedVisibilities.GetValueOrDefault(subjectUserId, PrivacyPreference.DefaultLastSeenVisibility).MapToActivityAudience());
}
