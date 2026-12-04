using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceSetMapper
{
    public static PreferenceSetResponse MapToResponse(this PartnerPreference preference, PreferenceEvaluation evaluation, bool redact, DateTimeOffset now)
    {
        var flat = LegacyCriteriaConversion.ToFlat(preference.Criteria);
        return new PreferenceSetResponse(
            preference.Id, preference.OwnerUserId, preference.ProfileId, preference.PreferenceNumber, preference.Name, preference.Description,
            preference.DescribeStatus(now), preference.IsPrimary, preference.Visibility.ToString(), preference.CurrentVersionNumber, preference.Revision,
            preference.HasUnpublishedChanges, preference.EffectiveFrom, preference.EffectiveTo, preference.LastConfirmedOn, preference.PublishedOn,
            evaluation.CompletionPercent, evaluation.CanActivate && preference.Status != PreferenceSetStatus.Archived,
            preference.Criteria.MapToResponses(redact), preference.PublishedCriteria.MapToResponses(redact), evaluation.MapToIssues(),
            flat.MinAge, flat.MaxAge, flat.MinHeightCm, flat.MaxHeightCm, flat.Religions, flat.MotherTongues, flat.Cities, flat.Educations, flat.MaritalStatuses,
            flat.ListMustHaves(), preference.UpdatedOn ?? preference.CreatedOn);
    }

    public static PreferenceSetSummaryResponse MapToSummary(this PartnerPreference preference, DateTimeOffset now) =>
        new(preference.Id, preference.OwnerUserId, preference.PreferenceNumber, preference.Name, preference.DescribeStatus(now), preference.CurrentVersionNumber,
            preference.HasUnpublishedChanges, preference.CompletionPercent, preference.Criteria.Count, preference.PublishedOn, preference.UpdatedOn ?? preference.CreatedOn);

    public static PartnerPreferenceStatisticsResponse MapToStatistics(this IReadOnlyList<PartnerPreference> preferences) =>
        new(
            preferences.Count,
            preferences.Count(preference => preference.Status == PreferenceSetStatus.Active),
            preferences.Count(preference => preference.Status == PreferenceSetStatus.Archived),
            preferences.Count(preference => preference.Status == PreferenceSetStatus.Draft),
            preferences.Count(preference => preference.Status == PreferenceSetStatus.Paused),
            preferences.Count(preference => preference.Status == PreferenceSetStatus.Expired),
            preferences.Count == 0 ? 0 : (int)Math.Round(preferences.Average(preference => preference.CompletionPercent)));

    public static string DescribeStatus(this PartnerPreference preference, DateTimeOffset now) =>
        (preference.IsDueToExpire(now) ? PreferenceSetStatus.Expired : preference.Status).ToString();
}
