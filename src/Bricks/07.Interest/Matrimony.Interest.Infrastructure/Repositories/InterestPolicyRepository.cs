using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestPolicyRepository(InterestDbContext context) : IInterestPolicyRepository
{
    public InterestPolicy Add(InterestPolicy entity) => context.InterestPolicies.Add(entity).Entity;

    public Task<InterestPolicy?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.InterestPolicies.FirstOrDefaultAsync(policy => policy.Id == id, cancellationToken);

    public Task<InterestPolicy?> FindPublishedAsync(InterestPolicyScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        context.InterestPolicies
            .Where(policy => policy.Scope == scope && policy.ScopeId == scopeId && policy.Status == InterestPolicyStatus.Published)
            .OrderByDescending(policy => policy.Version)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<InterestPolicy>> ListAsync(InterestPolicyScope? scope, Guid? scopeId, CancellationToken cancellationToken) =>
        await context.InterestPolicies.AsNoTracking()
            .Where(policy => (scope == null || policy.Scope == scope) && (scopeId == null || policy.ScopeId == scopeId))
            .OrderBy(policy => policy.Scope).ThenBy(policy => policy.ScopeId).ThenByDescending(policy => policy.Version)
            .ToListAsync(cancellationToken);

    public async Task<int> NextVersionAsync(InterestPolicyScope scope, Guid? scopeId, CancellationToken cancellationToken) =>
        (await context.InterestPolicies.IgnoreQueryFilters().Where(policy => policy.Scope == scope && policy.ScopeId == scopeId).MaxAsync(policy => (int?)policy.Version, cancellationToken) ?? 0) + 1;
}
