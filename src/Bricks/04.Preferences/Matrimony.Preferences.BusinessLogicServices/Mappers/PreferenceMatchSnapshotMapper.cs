using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceMatchSnapshotMapper
{
    public static MatchPreferenceSnapshot MapToMatchSnapshot(this PartnerPreference preference)
    {
        var flat = LegacyCriteriaConversion.ToFlat(preference.PublishedCriteria);
        return new MatchPreferenceSnapshot(
            preference.OwnerUserId, flat.MinAge, flat.MaxAge, flat.MinHeightCm, flat.MaxHeightCm,
            flat.Religions, flat.MotherTongues, flat.Cities, flat.Educations, flat.MaritalStatuses, flat.ListMustHaves(),
            preference.PublishedOn, PreferenceMatchRules.ListExclusions(preference.PublishedCriteria), PreferenceMatchRules.ListPassWhenUnknown(flat.ListMustHaves()), preference.CurrentVersionNumber,
            PreferenceMatchRules.ListMatchCriteria(preference.PublishedCriteria));
    }
}
