using Matrimony.Preferences.Domain.Entities;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class MatchPreferenceSnapshotMapper
{
    public static MatchPreferenceSnapshot MapToMatchSnapshot(this PartnerPreference entity) =>
        new(
            entity.OwnerUserId,
            entity.Criteria.MinAge,
            entity.Criteria.MaxAge,
            entity.Criteria.MinHeightCm,
            entity.Criteria.MaxHeightCm,
            entity.Criteria.Religions,
            entity.Criteria.MotherTongues,
            entity.Criteria.Cities,
            entity.Criteria.Educations,
            entity.Criteria.MaritalStatuses,
            entity.Criteria.ListMustHaves(),
            entity.UpdatedOn ?? entity.CreatedOn);
}
