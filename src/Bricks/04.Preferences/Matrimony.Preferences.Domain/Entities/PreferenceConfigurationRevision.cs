using Matrimony.Preferences.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PreferenceConfigurationRevision : AuditableEntity
{
    private PreferenceConfigurationRevision()
    {
    }

    public PreferenceConfigurationScope Scope { get; private set; }

    public Guid? ScopeId { get; private set; }

    public int Revision { get; private set; }

    public string Summary { get; private set; } = string.Empty;

    public Guid PublishedByUserId { get; private set; }

    public DateTimeOffset PublishedOn { get; private set; }

    public static PreferenceConfigurationRevision Record(PreferenceConfigurationScope scope, Guid? scopeId, int revision, string summary, Guid publishedByUserId, DateTimeOffset now) =>
        new() { Scope = scope, ScopeId = scopeId, Revision = revision, Summary = summary, PublishedByUserId = publishedByUserId, PublishedOn = now };
}
