using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceCriterionNormalizer
{
    public static PreferenceCriterion Normalize(PreferenceCriterion criterion, PreferenceFieldDefinition? definition) =>
        criterion with
        {
            Id = criterion.Id == Guid.Empty ? Guid.CreateVersion7() : criterion.Id,
            FieldCode = definition?.Code ?? criterion.FieldCode.Trim().ToUpperInvariant(),
            Values = criterion.IsNoPreference || !PreferenceOperatorRules.UsesValues(criterion.Operator) ? [] : Canonical(criterion.Values, definition),
            Minimum = criterion.IsNoPreference || !PreferenceOperatorRules.UsesRange(criterion.Operator) ? null : criterion.Minimum,
            Maximum = criterion.IsNoPreference || !PreferenceOperatorRules.UsesRange(criterion.Operator) ? null : criterion.Maximum,
            Unit = criterion.Unit.TrimToNull()?.ToUpperInvariant() ?? definition?.Units.FirstOrDefault(),
            Weight = criterion.IsScored ? criterion.Weight ?? definition?.DefaultWeight : null,
            Notes = criterion.Notes.TrimToNull(),
        };

    private static List<string> Canonical(IEnumerable<string> values, PreferenceFieldDefinition? definition) =>
        values.CleanDistinct()
            .Select(value => definition?.Options.FirstOrDefault(option => string.Equals(option, value, StringComparison.OrdinalIgnoreCase)) ?? value)
            .ToList();
}
