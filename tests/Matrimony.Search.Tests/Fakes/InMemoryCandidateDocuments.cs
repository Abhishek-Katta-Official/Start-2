using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Tests.Fakes;

public sealed class InMemoryCandidateDocuments(params CandidateSearchDocument[] seeded) : ICandidateSearchDocumentRepository
{
    private readonly List<CandidateSearchDocument> documents = [.. seeded];

    public IReadOnlyList<CandidateSearchDocument> Stored => documents;

    public void Add(CandidateSearchDocument document) => documents.Add(document);

    public Task<CandidateSearchDocument?> FindAsync(Guid candidateUserId, CancellationToken cancellationToken) =>
        Task.FromResult(documents.FirstOrDefault(document => document.CandidateUserId == candidateUserId));

    public Task<CandidatePage> SearchAsync(CandidateQuery query, SearchPaging paging, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<Guid>> ListMatchingIdsAsync(CandidateQuery query, int limit, CancellationToken cancellationToken) => ListIndexedUserIdsAsync(cancellationToken);

    public Task<IReadOnlyList<CandidateSearchDocument>> ListByUserIdsAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken) => ListForUpdateAsync(candidateUserIds, cancellationToken);

    public Task<IReadOnlyList<CandidateSearchDocument>> ListForUpdateAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<CandidateSearchDocument>>(documents.Where(document => candidateUserIds.Contains(document.CandidateUserId)).ToList());

    public Task<IReadOnlyList<Guid>> ListIndexedUserIdsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(documents.Select(document => document.CandidateUserId).ToList());

    public Task<IReadOnlyList<string>> ListDistinctValuesAsync(SearchFieldDefinition field, int limit, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<CandidateIndexHealth> CalculateHealthAsync(CancellationToken cancellationToken) => throw new NotSupportedException();
}
