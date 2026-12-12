using Matrimony.Search.Domain.Entities;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.Domain.Rules;

public static class CandidateActivityApplier
{
    public static int ApplyAll(IEnumerable<CandidateSearchDocument> documents, IReadOnlyDictionary<Guid, DateTimeOffset> lastActive, IReadOnlyDictionary<Guid, ActivityAudience> audiences) =>
        documents.Count(document => document.ApplyActivity(
            lastActive.TryGetValue(document.CandidateUserId, out var lastActiveOn) ? lastActiveOn : null,
            audiences.TryGetValue(document.CandidateUserId, out var audience) ? audience : null));
}
