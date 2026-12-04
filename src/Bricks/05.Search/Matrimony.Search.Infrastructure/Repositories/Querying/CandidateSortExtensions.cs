using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Infrastructure.Repositories.Querying;

public static class CandidateSortExtensions
{
    public static IOrderedQueryable<CandidateSearchDocument> ApplySort(this IQueryable<CandidateSearchDocument> source, SearchSort sort) => sort switch
    {
        SearchSort.RecentlyJoined => source.OrderByDescending(document => document.JoinedOn).ThenBy(document => document.CandidateUserId),
        SearchSort.AgeAscending => source.OrderBy(document => document.Facts.DateOfBirth == null).ThenByDescending(document => document.Facts.DateOfBirth).ThenBy(document => document.CandidateUserId),
        SearchSort.AgeDescending => source.OrderBy(document => document.Facts.DateOfBirth == null).ThenBy(document => document.Facts.DateOfBirth).ThenBy(document => document.CandidateUserId),
        SearchSort.HeightAscending => source.OrderBy(document => document.Facts.HeightCm == null).ThenBy(document => document.Facts.HeightCm).ThenBy(document => document.CandidateUserId),
        SearchSort.HeightDescending => source.OrderBy(document => document.Facts.HeightCm == null).ThenByDescending(document => document.Facts.HeightCm).ThenBy(document => document.CandidateUserId),
        _ => source.OrderByDescending(document => document.ProfileUpdatedOn).ThenBy(document => document.CandidateUserId),
    };
}
