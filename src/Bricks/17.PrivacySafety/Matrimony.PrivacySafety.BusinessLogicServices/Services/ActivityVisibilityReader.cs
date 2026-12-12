using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class ActivityVisibilityReader(IPrivacyPreferenceRepository preferences) : IActivityVisibilityReader
{
    public async Task<IReadOnlyDictionary<Guid, ActivityAudience>> ListAudiencesAsync(IReadOnlyCollection<Guid> subjectUserIds, CancellationToken cancellationToken) =>
        subjectUserIds.Count == 0
            ? new Dictionary<Guid, ActivityAudience>()
            : subjectUserIds.MapToActivityAudiences(await preferences.ListLastSeenVisibilitiesAsync(subjectUserIds, cancellationToken));
}
