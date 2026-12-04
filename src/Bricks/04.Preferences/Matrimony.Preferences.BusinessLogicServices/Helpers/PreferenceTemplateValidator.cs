using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceTemplateValidator(PreferenceFieldResolver fields)
{
    public async Task<IReadOnlyList<PreferenceCriterion>> ValidateAsync(PreferenceTemplateRequest request, Guid? tenantId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 150) throw new BusinessRuleException("preferences.invalid_template", "A template needs a name of at most 150 characters.");
        var effective = await fields.ReadAsync(tenantId, null, cancellationToken);
        var criteria = PreferenceCriteriaEditor.NormalizeAll(request.Criteria.MapToCriteria());
        var issues = criteria.SelectMany(criterion => PreferenceCriterionValidation.ListIssues(criterion, PreferenceEvaluator.FindField(effective, criterion.FieldCode))).Concat(PreferenceConflictDetection.List(criteria)).ToList();
        return issues.Count == 0 ? criteria : throw PreferenceErrors.InvalidCriteria(issues.Select(issue => issue.Describe()).ToList());
    }
}
