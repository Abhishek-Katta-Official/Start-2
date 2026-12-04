using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Search;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class CandidateProjectionBuilder(ISearchCandidateSource candidates, IMemberStatusReader statuses, IMemberPlacementReader placements, ICandidateSearchDocumentRepository documents, ISearchUnitOfWork unitOfWork, SearchClock clock)
{
    public Task RefreshAsync(Guid candidateUserId, CancellationToken cancellationToken) => RefreshManyAsync([candidateUserId], cancellationToken);

    public async Task RefreshManyAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken)
    {
        foreach (var candidateUserId in candidateUserIds)
        {
            await ApplyAsync(candidateUserId, cancellationToken);
        }
        if (candidateUserIds.Count > 0) await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ApplyAsync(Guid candidateUserId, CancellationToken cancellationToken)
    {
        var snapshot = await candidates.FindAsync(candidateUserId, cancellationToken);
        var document = await documents.FindAsync(candidateUserId, cancellationToken);
        if (snapshot is null) document?.Withdraw(clock.Now);
        else (document ?? Track(CandidateSearchDocument.Create(candidateUserId))).Apply(await BuildEntryAsync(snapshot, cancellationToken), clock.Now);
    }

    private async Task<CandidateIndexEntry> BuildEntryAsync(SearchCandidateSnapshot snapshot, CancellationToken cancellationToken) =>
        snapshot.MapToIndexEntry(await statuses.FindStatusAsync(snapshot.OwnerUserId, cancellationToken), await placements.ReadAsync(snapshot.OwnerUserId, cancellationToken));

    private CandidateSearchDocument Track(CandidateSearchDocument document)
    {
        documents.Add(document);
        return document;
    }
}
