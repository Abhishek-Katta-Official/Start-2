using Matrimony.SharedKernel.Matching;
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

    public static ShortlistItemResponse MapToItem(this ShortlistEntry entry, MatchProfileSnapshot? candidate, bool isAlreadySaved) =>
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
            candidate is null ? null : new ShortlistCandidateResponse(candidate.DisplayName, candidate.Initials, candidate.Age, candidate.City, candidate.HighestEducation, candidate.Occupation));

    public static ShortlistItemsResponse MapToItems(this MemberShortlist shortlist, IReadOnlyList<ShortlistEntry> items, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, ShortlistCapacity capacity) =>
        new(
            shortlist.MapToSummary(items.Count),
            items.Select(item => item.MapToItem(people.GetValueOrDefault(item.CandidateUserId), false)).ToList(),
            capacity.Limit,
            capacity.HasPaidPlan);
}
