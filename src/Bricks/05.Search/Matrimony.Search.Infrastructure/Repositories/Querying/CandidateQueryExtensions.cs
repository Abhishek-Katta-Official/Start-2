using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Search.Infrastructure.Repositories.Querying;

public static class CandidateQueryExtensions
{
    public static IQueryable<CandidateSearchDocument> ApplyQuery(this IQueryable<CandidateSearchDocument> source, CandidateQuery query) =>
        query.Filters.Aggregate(
            source.ApplyEligibility(query).ApplyScope(query.Scope),
            (current, pair) => current.Where(CandidatePredicates.Build(pair.Field, pair.Filter, query.Today, query.IsAudienceRestricted)));

    private static IQueryable<CandidateSearchDocument> ApplyEligibility(this IQueryable<CandidateSearchDocument> source, CandidateQuery query)
    {
        var excluded = query.ExcludedUserIds.ToList();
        var eligible = query.IsDiscoverableOnly ? source.Where(document => document.IsDiscoverable) : source;
        return excluded.Count == 0 ? eligible : eligible.Where(document => !excluded.Contains(document.CandidateUserId));
    }

    private static IQueryable<CandidateSearchDocument> ApplyScope(this IQueryable<CandidateSearchDocument> source, StaffScope? scope)
    {
        if (scope is null || scope.IsPlatformWide) return source;
        var tenantIds = scope.TenantIds.ToList();
        var branchIds = scope.BranchIds.ToList();
        return source.Where(document => (document.TenantId != null && tenantIds.Contains(document.TenantId.Value)) || (document.BranchId != null && branchIds.Contains(document.BranchId.Value)));
    }
}
