using Matrimony.Admin.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Admin.Domain.Entities;

public sealed class ConfigurationDocument : AuditableEntity
{
    private ConfigurationDocument()
    {
    }

    public string Area { get; private set; } = string.Empty;

    public string Key { get; private set; } = string.Empty;

    public string? PublishedContent { get; private set; }

    public string? DraftContent { get; private set; }

    public int Version { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public Guid? PublishedByUserId { get; private set; }

    public DateTimeOffset? DraftSavedOn { get; private set; }

    public bool HasDraft => DraftContent is not null;

    public static ConfigurationDocument Create(string area, string key) =>
        new() { Area = ConfigurationRules.RequireArea(area), Key = key.Trim().ToLowerInvariant() };

    public void SaveDraft(string content, DateTimeOffset now)
    {
        DraftContent = ConfigurationRules.RequireContent(content);
        DraftSavedOn = now;
    }

    public void Publish(Guid publishedByUserId, DateTimeOffset now)
    {
        PublishedContent = DraftContent ?? throw new BusinessRuleException("configuration.nothing_to_publish", "There are no unpublished changes.");
        DraftContent = null;
        Version += 1;
        PublishedOn = now;
        PublishedByUserId = publishedByUserId;
    }

    public void DiscardDraft() => DraftContent = null;
}
