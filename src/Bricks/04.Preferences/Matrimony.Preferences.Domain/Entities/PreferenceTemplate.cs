using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PreferenceTemplate : AuditableEntity
{
    private PreferenceTemplate()
    {
    }

    public PreferenceConfigurationScope Scope { get; private set; }

    public Guid? ScopeId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public List<PreferenceCriterion> Criteria { get; private set; } = [];

    public bool IsPublished { get; private set; }

    public bool IsActive { get; private set; } = true;

    public DateTimeOffset? PublishedOn { get; private set; }

    public static PreferenceTemplate Create(PreferenceConfigurationScope scope, Guid? scopeId) =>
        new() { Scope = scope, ScopeId = scope == PreferenceConfigurationScope.Platform ? null : scopeId };

    public void Change(string name, string? description, IReadOnlyList<PreferenceCriterion> criteria, bool isActive) =>
        (Name, Description, Criteria, IsActive) = (name, description, [.. criteria], isActive);

    public void Publish(DateTimeOffset now) => (IsPublished, PublishedOn) = (true, now);

    public bool IsAvailableTo(Guid? tenantId) =>
        IsPublished && IsActive && (Scope == PreferenceConfigurationScope.Platform || (tenantId is { } id && ScopeId == id));
}
