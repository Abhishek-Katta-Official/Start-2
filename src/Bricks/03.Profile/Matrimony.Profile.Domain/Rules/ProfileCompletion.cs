using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileCompletion
{
    public static ProfileCompletionResult Calculate(MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields)
    {
        var visible = fields.Where(field => field.Visible).ToList();
        var sections = ProfileFieldCatalogue.SectionWeights.Select(weight => CalculateSection(profile, weight.Key, weight.Value, visible.Where(field => field.Section == weight.Key).ToList())).ToList();
        var missing = visible.Where(field => field.Required && !ProfileFieldValues.IsFilled(field.Definition.Read(profile))).Select(field => new MissingProfileField(field.Code, field.Label)).ToList();
        var percent = (int)Math.Round(sections.Sum(section => section.Weight * section.Percent) / (double)ProfileFieldCatalogue.SectionWeights.Values.Sum());
        return new ProfileCompletionResult(percent, sections, missing, visible.Count(field => field.Required));
    }

    private static SectionCompletion CalculateSection(MemberProfile profile, ProfileSection section, int weight, IReadOnlyList<EffectiveProfileField> fields)
    {
        var required = fields.Where(field => field.Required).ToList();
        var missing = required.Where(field => !ProfileFieldValues.IsFilled(field.Definition.Read(profile))).Select(field => field.Code).ToList();
        var percent = required.Count > 0 ? (int)Math.Round((required.Count - missing.Count) * 100.0 / required.Count) : AnyFilledPercent(profile, fields);
        return new SectionCompletion(section, weight, percent, missing);
    }

    private static int AnyFilledPercent(MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields) =>
        fields.Any(field => ProfileFieldValues.IsFilled(field.Definition.Read(profile))) ? 100 : 0;
}
