using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceCriterionResponseMapper
{
    public const string HiddenValue = "Hidden";

    public static PreferenceCriterionResponse MapToResponse(this PreferenceCriterion criterion, bool redact)
    {
        var definition = PreferenceFieldCatalogue.Find(criterion.FieldCode);
        var hide = redact && definition?.IsSensitive == true;
        return new PreferenceCriterionResponse(
            criterion.Id, criterion.FieldCode, definition?.Label ?? criterion.FieldCode, definition?.Section.ToString() ?? "Custom",
            criterion.MatchMode.ToString(), criterion.Operator.ToString(), hide ? [] : criterion.Values, hide ? null : criterion.Minimum, hide ? null : criterion.Maximum,
            criterion.Unit, criterion.Weight, criterion.Priority, criterion.IsEnabled, criterion.IsNegotiable, criterion.IsNoPreference, hide ? null : criterion.Notes,
            hide ? HiddenValue : PreferenceCriterionFormatter.DescribeValue(criterion), definition?.IsSensitive == true, hide);
    }

    public static IReadOnlyList<PreferenceCriterionResponse> MapToResponses(this IEnumerable<PreferenceCriterion> criteria, bool redact) =>
        criteria.Select(criterion => criterion.MapToResponse(redact)).ToList();

    public static IReadOnlyList<PreferenceSummaryLineResponse> MapToSummaryLines(this IEnumerable<PreferenceCriterion> criteria, bool redact) =>
        criteria.Where(criterion => criterion.IsEnabled)
            .Select(criterion => criterion.MapToResponse(redact))
            .Select(response => new PreferenceSummaryLineResponse(response.Section, response.FieldCode, response.Label, PreferenceCriterionFormatter.DescribeMode(Enum.Parse<Domain.Enums.PreferenceMatchMode>(response.MatchMode)), response.Summary, response.IsNegotiable))
            .ToList();
}
