using Matrimony.Search.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Domain.Entities;

public sealed class SearchConfigurationRevision : AuditableEntity
{
    private SearchConfigurationRevision()
    {
    }

    public SearchConfigurationScope Scope { get; private set; }

    public Guid? ScopeId { get; private set; }

    public int RevisionNumber { get; private set; }

    public Guid ChangedByUserId { get; private set; }

    public int OverrideCount { get; private set; }

    public DateTimeOffset PublishedOn { get; private set; }

    public static SearchConfigurationRevision Create(SearchConfigurationScope scope, Guid? scopeId, int revisionNumber, Guid changedByUserId, int overrideCount, DateTimeOffset now) =>
        new() { Scope = scope, ScopeId = scope == SearchConfigurationScope.Platform ? null : scopeId, RevisionNumber = revisionNumber, ChangedByUserId = changedByUserId, OverrideCount = overrideCount, PublishedOn = now };
}
