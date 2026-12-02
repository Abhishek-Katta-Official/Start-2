using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public static class PreferenceCriteriaEditor
{
    public static IReadOnlyList<PreferenceCriterion> Apply(IReadOnlyList<PreferenceCriterion> current, IReadOnlyList<PreferenceCriterionRequest> upserts, IReadOnlyList<Guid> removedIds)
    {
        var kept = current.Where(criterion => !removedIds.Contains(criterion.Id)).ToList();
        var changed = upserts.Select(request => Normalize(request.MapToCriterion(kept.FirstOrDefault(criterion => criterion.Id == request.Id)))).ToList();
        return kept.Where(criterion => changed.All(update => update.Id != criterion.Id)).Concat(changed).ToList();
    }

    public static IReadOnlyList<PreferenceCriterion> NormalizeAll(IEnumerable<PreferenceCriterion> criteria) =>
        criteria.Select(Normalize)
            .OrderBy(criterion => PreferenceFieldCatalogue.Find(criterion.FieldCode)?.DisplayOrder ?? int.MaxValue)
            .ThenBy(criterion => criterion.Priority)
            .ToList();

    public static PreferenceCriterion RequireCriterion(IReadOnlyList<PreferenceCriterion> criteria, Guid criterionId) =>
        criteria.FirstOrDefault(criterion => criterion.Id == criterionId) ?? throw new SharedKernel.BusinessRuleException("preferences.criterion_not_found", "That criterion does not exist.");

    private static PreferenceCriterion Normalize(PreferenceCriterion criterion) =>
        PreferenceCriterionNormalizer.Normalize(criterion, PreferenceFieldCatalogue.Find(criterion.FieldCode));
}
