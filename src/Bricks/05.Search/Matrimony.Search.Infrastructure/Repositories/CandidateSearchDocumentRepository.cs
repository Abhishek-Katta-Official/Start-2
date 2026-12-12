using System.Linq.Expressions;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.Infrastructure.Persistence;
using Matrimony.Search.Infrastructure.Repositories.Querying;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Repositories;

public sealed class CandidateSearchDocumentRepository(SearchDbContext context) : ICandidateSearchDocumentRepository
{
    public void Add(CandidateSearchDocument document) => context.CandidateSearchDocuments.Add(document);

    public Task<CandidateSearchDocument?> FindAsync(Guid candidateUserId, CancellationToken cancellationToken) =>
        context.CandidateSearchDocuments.FirstOrDefaultAsync(document => document.CandidateUserId == candidateUserId, cancellationToken);

    public async Task<CandidatePage> SearchAsync(CandidateQuery query, SearchPaging paging, CancellationToken cancellationToken)
    {
        var matching = context.CandidateSearchDocuments.AsNoTracking().ApplyQuery(query);
        var total = await matching.CountAsync(cancellationToken);
        var items = await matching.ApplySort(query.Sort).Skip(paging.Skip).Take(paging.PageSize).ToListAsync(cancellationToken);
        return new CandidatePage(items, total);
    }

    public async Task<IReadOnlyList<Guid>> ListMatchingIdsAsync(CandidateQuery query, int limit, CancellationToken cancellationToken) =>
        await context.CandidateSearchDocuments.AsNoTracking().ApplyQuery(query).ApplySort(query.Sort).Select(document => document.CandidateUserId).Take(limit).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CandidateSearchDocument>> ListByUserIdsAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken) =>
        await context.CandidateSearchDocuments.AsNoTracking().Where(document => candidateUserIds.Contains(document.CandidateUserId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CandidateSearchDocument>> ListForUpdateAsync(IReadOnlyCollection<Guid> candidateUserIds, CancellationToken cancellationToken) =>
        await context.CandidateSearchDocuments.Where(document => candidateUserIds.Contains(document.CandidateUserId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListIndexedUserIdsAsync(CancellationToken cancellationToken) =>
        await context.CandidateSearchDocuments.AsNoTracking().Where(document => document.ProfileStatus != CandidateSearchDocument.RemovedStatus).Select(document => document.CandidateUserId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> ListDistinctValuesAsync(SearchFieldDefinition field, int limit, CancellationToken cancellationToken) =>
        field.Selector is Expression<Func<CandidateSearchDocument, string?>> selector
            ? await context.CandidateSearchDocuments.AsNoTracking().Where(document => document.IsDiscoverable).Select(selector).Where(value => value != null).Select(value => value!).Distinct().OrderBy(value => value).Take(limit).ToListAsync(cancellationToken)
            : [];

    public async Task<CandidateIndexHealth> CalculateHealthAsync(CancellationToken cancellationToken) =>
        new(
            await context.CandidateSearchDocuments.CountAsync(cancellationToken),
            await context.CandidateSearchDocuments.CountAsync(document => document.IsDiscoverable, cancellationToken),
            await context.CandidateSearchDocuments.MaxAsync(document => (DateTimeOffset?)document.IndexedOn, cancellationToken),
            await context.CandidateSearchDocuments.MinAsync(document => (DateTimeOffset?)document.IndexedOn, cancellationToken),
            CandidateSearchDocument.CurrentProjectionVersion);
}
