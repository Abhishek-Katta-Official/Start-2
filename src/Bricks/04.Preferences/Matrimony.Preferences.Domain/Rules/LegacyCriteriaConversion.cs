using Matrimony.Preferences.Domain.Criteria;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Domain.Rules;

public static class LegacyCriteriaConversion
{
    public static PartnerCriteria ToFlat(IReadOnlyList<PreferenceCriterion> criteria) =>
        new(
            (int?)FindRange(criteria, PreferenceFieldCodes.Age)?.Minimum,
            (int?)FindRange(criteria, PreferenceFieldCodes.Age)?.Maximum,
            (int?)FindRange(criteria, PreferenceFieldCodes.Height)?.Minimum,
            (int?)FindRange(criteria, PreferenceFieldCodes.Height)?.Maximum,
            ListValues(criteria, PreferenceFieldCodes.Religion),
            ListValues(criteria, PreferenceFieldCodes.MotherTongue),
            ListValues(criteria, PreferenceFieldCodes.PreferredCity),
            ListValues(criteria, PreferenceFieldCodes.Qualification),
            ListValues(criteria, PreferenceFieldCodes.MaritalStatus),
            criteria.Where(criterion => IsLegacyInclusive(criterion) && criterion.MatchMode == PreferenceMatchMode.MustHave)
                .Select(criterion => PreferenceFieldCodes.MustHaveCriterionOfField.GetValueOrDefault(criterion.FieldCode))
                .OfType<string>()
                .Distinct()
                .ToList());

    public static List<PreferenceCriterion> Merge(IReadOnlyList<PreferenceCriterion> existing, PartnerCriteria flat) =>
        [.. existing.Where(criterion => !(criterion.IsInclusive && PreferenceFieldCodes.MustHaveCriterionOfField.ContainsKey(criterion.FieldCode))), .. FromFlat(existing, flat)];

    private static IEnumerable<PreferenceCriterion> FromFlat(IReadOnlyList<PreferenceCriterion> existing, PartnerCriteria flat) =>
        new[]
        {
            BuildRange(existing, flat, PreferenceFieldCodes.Age, flat.MinAge, flat.MaxAge),
            BuildRange(existing, flat, PreferenceFieldCodes.Height, flat.MinHeightCm, flat.MaxHeightCm),
            BuildList(existing, flat, PreferenceFieldCodes.Religion, flat.Religions),
            BuildList(existing, flat, PreferenceFieldCodes.MotherTongue, flat.MotherTongues),
            BuildList(existing, flat, PreferenceFieldCodes.PreferredCity, flat.Cities),
            BuildList(existing, flat, PreferenceFieldCodes.Qualification, flat.Educations),
            BuildList(existing, flat, PreferenceFieldCodes.MaritalStatus, flat.MaritalStatuses),
        }.OfType<PreferenceCriterion>();

    private static PreferenceCriterion? BuildRange(IReadOnlyList<PreferenceCriterion> existing, PartnerCriteria flat, string fieldCode, int? minimum, int? maximum) =>
        minimum is null && maximum is null
            ? null
            : Build(existing, flat, fieldCode, minimum is null ? PreferenceOperator.LessThan : maximum is null ? PreferenceOperator.GreaterThan : PreferenceOperator.Between, [], minimum, maximum);

    private static PreferenceCriterion? BuildList(IReadOnlyList<PreferenceCriterion> existing, PartnerCriteria flat, string fieldCode, IReadOnlyList<string> values) =>
        values.Count == 0 ? null : Build(existing, flat, fieldCode, PreferenceOperator.In, values, null, null);

    private static PreferenceCriterion Build(IReadOnlyList<PreferenceCriterion> existing, PartnerCriteria flat, string fieldCode, PreferenceOperator operation, IReadOnlyList<string> values, int? minimum, int? maximum)
    {
        var previous = existing.FirstOrDefault(criterion => criterion.IsInclusive && string.Equals(criterion.FieldCode, fieldCode, StringComparison.OrdinalIgnoreCase));
        var mode = flat.ListMustHaves().Contains(PreferenceFieldCodes.MustHaveCriterionOfField[fieldCode], StringComparer.OrdinalIgnoreCase) ? PreferenceMatchMode.MustHave : PreferenceMatchMode.Preferred;
        return new PreferenceCriterion(previous?.Id ?? Guid.CreateVersion7(), fieldCode, mode, operation, [.. values], minimum, maximum, null, null, previous?.Priority ?? PreferenceCriterion.DefaultPriority, true, previous?.IsNegotiable ?? true, false, previous?.Notes);
    }

    private static PreferenceCriterion? FindRange(IReadOnlyList<PreferenceCriterion> criteria, string fieldCode) =>
        criteria.Where(criterion => IsLegacyInclusive(criterion) && criterion.FieldCode == fieldCode && PreferenceCriterionMath.IsRange(criterion)).OrderBy(criterion => criterion.MatchMode).FirstOrDefault();

    private static List<string> ListValues(IReadOnlyList<PreferenceCriterion> criteria, string fieldCode) =>
        criteria.Where(criterion => IsLegacyInclusive(criterion) && criterion.FieldCode == fieldCode).SelectMany(criterion => criterion.Values).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    private static bool IsLegacyInclusive(PreferenceCriterion criterion) => criterion.IsUsable && criterion.IsInclusive;
}
