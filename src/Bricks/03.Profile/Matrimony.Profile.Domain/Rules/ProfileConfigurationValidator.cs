using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileConfigurationValidator
{
    public static void EnsureAllowed(IReadOnlyList<EffectiveProfileField> parents, IReadOnlyList<ProfileFieldOverride> overrides)
    {
        var duplicates = overrides.GroupBy(item => item.FieldCode).Where(group => group.Count() > 1).Select(group => $"{group.Key}: The field is listed more than once.");
        var violations = overrides.SelectMany(item => ProfileFieldConfigurationRules.ListViolations(RequireParent(parents, item.FieldCode), item));
        var problems = duplicates.Concat(violations).ToList();
        if (problems.Count > 0) throw new SharedKernel.BusinessRuleException("profile.configuration_rejected", "Some settings break platform or higher-level rules.", problems);
    }

    private static EffectiveProfileField RequireParent(IReadOnlyList<EffectiveProfileField> parents, string fieldCode) =>
        parents.FirstOrDefault(field => field.Code == fieldCode) ?? EffectiveProfileField.FromDefinition(ProfileFieldCatalogue.Require(fieldCode));
}
