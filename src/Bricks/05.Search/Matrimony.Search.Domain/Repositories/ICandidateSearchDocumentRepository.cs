using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Repositories;

public interface ICandidateSearchDocumentRepository
{
    void Add(CandidateSearchDocument document);

    Task<CandidateSearchDocument?> FindAsync(Guid candidateUserId, CancellationToken cancellationToken);

    Task<CandidatePage> SearchAsync(CandidateQuery query, SearchPaging paging, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListMatchingIdsAsync(CandidateQuery query, int limit, CancellationToken cancellationToken);

    Task<IReadOnlyList<CandidateSearchDocument>> ListByUserIdsAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<CandidateSearchDocument>> ListForUpdateAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListIndexedUserIdsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> ListDistinctValuesAsync(SearchFieldDefinition field, int limit, CancellationToken cancellationToken);

    Task<CandidateIndexHealth> CalculateHealthAsync(CancellationToken cancellationToken);
}
