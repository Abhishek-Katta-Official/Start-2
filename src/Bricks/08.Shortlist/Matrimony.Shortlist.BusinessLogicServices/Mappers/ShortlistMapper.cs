using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Values;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;
using Matrimony.Shortlist.Models.ValueObjects;

namespace Matrimony.Shortlist.BusinessLogicServices.Mappers;

public static class ShortlistMapper
{
    public static ShortlistEntryResponse MapToResponse(this ShortlistEntry entry, MatchProfileSnapshot candidate) =>
        new(
            entry.Id,
            entry.CandidateUserId,
            candidate.DisplayName,
            candidate.Initials,
            candidate.Age,
            candidate.City,
            candidate.Religion,
            candidate.HighestEducation,
            candidate.Occupation,
            entry.Note,
            entry.CreatedOn,
            entry.IsAddedOnBehalf);

    public static ShortlistResponse MapToShortlist(this IReadOnlyList<ShortlistEntry> entries, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, int limit, bool hasPaidPlan) =>
        new(
            entries.Where(entry => people.ContainsKey(entry.CandidateUserId)).OrderByDescending(entry => entry.CreatedOn).Select(entry => entry.MapToResponse(people[entry.CandidateUserId])).ToList(),
            limit,
            hasPaidPlan);

    public static ShortlistSettingsResponse MapToResponse(this ShortlistSettings settings) =>
        new(
            settings.FreeLimit,
            settings.PaidLimit,
            settings.UpdatedOn,
            settings.MaxShortlists,
            settings.AllowNotes,
            settings.MaxNotesPerCandidate,
            settings.NoteMaxLength,
            settings.AllowCustomTags,
            settings.MaxTagsPerMember,
            settings.MaxTagsPerCandidate,
            settings.AllowComparison,
            settings.MaxCandidatesForComparison,
            settings.AllowReminders,
            settings.MaxRemindersPerCandidate);

    public static ShortlistSettingsChange MapToChange(this ShortlistSettingsRequest request) =>
        new(
            request.FreeLimit,
            request.PaidLimit,
            request.MaxShortlists,
            request.AllowNotes,
            request.MaxNotesPerCandidate,
            request.NoteMaxLength,
            request.AllowCustomTags,
            request.MaxTagsPerMember,
            request.MaxTagsPerCandidate,
            request.AllowComparison,
            request.MaxCandidatesForComparison,
            request.AllowReminders,
            request.MaxRemindersPerCandidate);

    public static ShortlistEntryStatisticsResponse MapToStatisticsResponse(this IReadOnlyList<ShortlistEntry> entries)
    {
        var statistics = new ShortlistEntryStatistics(entries.Count, entries.Count, 0);
        return new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
    }
}
