using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Activity;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Safety;
using Matrimony.SharedKernel.Search;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class CandidateProjectionBuilder(ISearchCandidateSource candidates, IMemberStatusReader statuses, IMemberPlacementReader placements, IMemberActivityReader activity, IActivityVisibilityReader visibility, IVerificationStatusReader verification, ICandidateSearchDocumentRepository documents, ISearchUnitOfWork unitOfWork, SearchClock clock)
{
    public Task RefreshAsync(Guid candidateUserId, CancellationToken cancellationToken) => RefreshManyAsync([candidateUserId], cancellationToken);

    public Task RefreshManyAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken) =>
        unitOfWork.RetryOnConflictAsync(() => ApplyAndSaveAsync(candidateUserIds, cancellationToken));

    private async Task<int> ApplyAndSaveAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        var live = await ApplyAllAsync(candidateUserIds, cancellationToken);
        await ApplyActivityAsync(live, cancellationToken);
        await ApplyVerificationAsync(live, cancellationToken);
        if (candidateUserIds.Count > 0) await unitOfWork.SaveChangesAsync(cancellationToken);
        return live.Count;
    }

    private async Task<IReadOnlyList<CandidateSearchDocument>> ApplyAllAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        var live = new List<CandidateSearchDocument>();
        foreach (var candidateUserId in candidateUserIds)
        {
            live.AddRange(await ApplyAsync(candidateUserId, cancellationToken));
        }
        return live;
    }

    private async Task<IReadOnlyList<CandidateSearchDocument>> ApplyAsync(Guid candidateUserId, CancellationToken cancellationToken) =>
        await candidates.FindAsync(candidateUserId, cancellationToken) is { } snapshot
            ? [await ApplySnapshotAsync(candidateUserId, snapshot, cancellationToken)]
            : Withdraw(await documents.FindAsync(candidateUserId, cancellationToken));

    private async Task<CandidateSearchDocument> ApplySnapshotAsync(Guid candidateUserId, SearchCandidateSnapshot snapshot, CancellationToken cancellationToken)
    {
        var document = await documents.FindAsync(candidateUserId, cancellationToken) ?? Track(CandidateSearchDocument.Create(candidateUserId));
        document.Apply(await BuildEntryAsync(snapshot, cancellationToken), clock.Now);
        return document;
    }

    private IReadOnlyList<CandidateSearchDocument> Withdraw(CandidateSearchDocument? document)
    {
        document?.Withdraw(clock.Now);
        return [];
    }

    private async Task ApplyActivityAsync(IReadOnlyList<CandidateSearchDocument> live, CancellationToken cancellationToken)
    {
        var userIds = live.Select(document => document.CandidateUserId).ToList();
        if (userIds.Count > 0) CandidateActivityApplier.ApplyAll(live, await activity.ListLastActiveAsync(userIds, cancellationToken), await visibility.ListAudiencesAsync(userIds, cancellationToken));
    }

    private async Task ApplyVerificationAsync(IReadOnlyList<CandidateSearchDocument> live, CancellationToken cancellationToken)
    {
        var current = await verification.ListCurrentAsync(live.Select(document => document.CandidateUserId).ToList(), cancellationToken);
        foreach (var document in live) document.ApplyVerification(current.GetValueOrDefault(document.CandidateUserId)?.Select(attribute => attribute.TypeCode) ?? []);
    }

    private async Task<CandidateIndexEntry> BuildEntryAsync(SearchCandidateSnapshot snapshot, CancellationToken cancellationToken) =>
        snapshot.MapToIndexEntry(await statuses.FindStatusAsync(snapshot.OwnerUserId, cancellationToken), await placements.ReadAsync(snapshot.OwnerUserId, cancellationToken));

    private CandidateSearchDocument Track(CandidateSearchDocument document)
    {
        documents.Add(document);
        return document;
    }
}
