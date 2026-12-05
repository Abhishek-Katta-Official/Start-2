using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;
using Matrimony.Shortlist.Models.ValueObjects;

namespace Matrimony.Shortlist.BusinessLogicServices.Mappers;

public static class ShortlistItemMapper
{
    public static ShortlistEntryDraft MapToDraft(this ShortlistItemRequest request) =>
        new(
            request.CandidateUserId,
            request.Note,
            ShortlistValueParser.Parse(request.Source, ShortlistItemSource.Manual),
            ShortlistValueParser.Parse(request.Priority, ShortlistPriority.Normal),
            ShortlistValueParser.Parse(request.ReviewStatus, ShortlistReviewStatus.Saved));

    public static ShortlistSummaryResponse MapToSummary(this MemberShortlist shortlist, int candidateCount) =>
        new(shortlist.Id, shortlist.Name, shortlist.Description, shortlist.IsDefault, shortlist.Status.ToString(), shortlist.DisplayOrder, candidateCount, shortlist.LastActivityOn);

    public static ShortlistItemResponse MapToItem(this ShortlistEntry entry, MatchProfileSnapshot? candidate, bool isAlreadySaved, ShortlistItemExtras extras) =>
        new(
            entry.Id,
            entry.ShortlistId,
            entry.CandidateUserId,
            entry.Source.ToString(),
            entry.Priority.ToString(),
            entry.ReviewStatus.ToString(),
            entry.DisplayOrder,
            entry.Note,
            entry.CreatedOn,
            entry.IsAddedOnBehalf,
            isAlreadySaved,
            candidate is not null,
            candidate is null ? null : new ShortlistCandidateResponse(candidate.DisplayName, candidate.Initials, candidate.Age, candidate.City, candidate.HighestEducation, candidate.Occupation),
            extras.TagsFor(entry.Id).Select(tag => tag.MapToResponse()).ToList(),
            extras.NoteCounts.GetValueOrDefault(entry.Id),
            extras.ReminderCounts.GetValueOrDefault(entry.Id));

    public static ShortlistItemsResponse MapToItems(this MemberShortlist shortlist, ShortlistItemPage page, int candidateCount, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, ShortlistItemExtras extras, ShortlistCapacity capacity) =>
        new(
            shortlist.MapToSummary(candidateCount),
            page.Items.Select(item => item.MapToItem(people.GetValueOrDefault(item.CandidateUserId), false, extras)).ToList(),
            capacity.Limit,
            capacity.HasPaidPlan,
            page.TotalCount,
            page.Page,
            page.PageSize);
}
