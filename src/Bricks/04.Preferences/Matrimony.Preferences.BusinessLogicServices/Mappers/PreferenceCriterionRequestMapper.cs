using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceCriterionRequestMapper
{
    public static PreferenceCriterion MapToCriterion(this PreferenceCriterionRequest request, PreferenceCriterion? existing)
    {
        var definition = PreferenceFieldCatalogue.Find(existing?.FieldCode ?? request.FieldCode);
        return new PreferenceCriterion(
            existing?.Id ?? Guid.Empty,
            existing?.FieldCode ?? request.FieldCode ?? string.Empty,
            EnumReader.ReadOptional<PreferenceMatchMode>(request.MatchMode, "Match mode") ?? existing?.MatchMode ?? definition?.DefaultMode ?? PreferenceMatchMode.Preferred,
            EnumReader.ReadOptional<PreferenceOperator>(request.Operator, "Operator") ?? existing?.Operator ?? definition?.Operators.FirstOrDefault() ?? PreferenceOperator.In,
            [.. request.Values ?? []],
            request.Minimum,
            request.Maximum,
            request.Unit,
            request.Weight,
            request.Priority ?? existing?.Priority ?? PreferenceCriterion.DefaultPriority,
            request.IsEnabled ?? existing?.IsEnabled ?? true,
            request.IsNegotiable ?? existing?.IsNegotiable ?? true,
            request.IsNoPreference ?? false,
            request.Notes);
    }

    public static IReadOnlyList<PreferenceCriterion> MapToCriteria(this IEnumerable<PreferenceCriterionRequest>? requests) =>
        (requests ?? []).Select(request => request.MapToCriterion(null) with { Id = Guid.CreateVersion7() }).ToList();
}
