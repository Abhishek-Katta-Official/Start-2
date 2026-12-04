using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Search.Domain.Rules;

public static class CompatibilityRanking
{
    public static IReadOnlyList<Guid> SelectPage(IReadOnlyList<Guid> candidateIds, IReadOnlyDictionary<Guid, MatchScore> scores, SearchPaging paging) =>
        candidateIds.OrderByDescending(id => ScoreOf(scores, id)).ThenBy(id => id).Skip(paging.Skip).Take(paging.PageSize).ToList();

    public static IReadOnlyList<CandidateSearchDocument> Order(IEnumerable<CandidateSearchDocument> documents, IReadOnlyDictionary<Guid, MatchScore> scores) =>
        documents.OrderByDescending(document => ScoreOf(scores, document.CandidateUserId)).ThenBy(document => document.CandidateUserId).ToList();

    private static int ScoreOf(IReadOnlyDictionary<Guid, MatchScore> scores, Guid candidateId) => scores.TryGetValue(candidateId, out var score) ? score.Percent : -1;
}
