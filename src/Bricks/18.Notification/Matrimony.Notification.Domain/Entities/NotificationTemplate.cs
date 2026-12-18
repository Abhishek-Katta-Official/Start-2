using System.Text.Json;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Entities;

public sealed class NotificationTemplate : AuditableEntity
{
    public const string DefaultLocale = "en-IN";

    private NotificationTemplate()
    {
    }

    public string TemplateCode { get; private set; } = string.Empty;

    public DeliveryChannel Channel { get; private set; }

    public string Locale { get; private set; } = DefaultLocale;

    public int Version { get; private set; }

    public NotificationTemplateStatus Status { get; private set; }

    public string? SubjectTemplate { get; private set; }

    public string BodyTemplate { get; private set; } = string.Empty;

    public string AllowedVariablesJson { get; private set; } = "[]";

    public DateTimeOffset? EffectiveFrom { get; private set; }

    public static NotificationTemplate CreateDraft(string templateCode, DeliveryChannel channel, string locale, int version, TemplateText text) =>
        new()
        {
            TemplateCode = templateCode,
            Channel = channel,
            Locale = locale,
            Version = version,
            Status = NotificationTemplateStatus.Draft,
            SubjectTemplate = text.Subject,
            BodyTemplate = text.Body,
            AllowedVariablesJson = JsonSerializer.Serialize(text.AllowedVariables),
        };

    public TemplateText ToText() => new(SubjectTemplate, BodyTemplate, JsonSerializer.Deserialize<string[]>(AllowedVariablesJson) ?? []);

    public void Revise(TemplateText text)
    {
        TemplateLifecycle.EnsureEditable(Status);
        (SubjectTemplate, BodyTemplate, AllowedVariablesJson) = (text.Subject, text.Body, JsonSerializer.Serialize(text.AllowedVariables));
    }

    public void Publish(DateTimeOffset now) => (Status, EffectiveFrom) = (TemplateLifecycle.Publish(Status), now);

    public void Retire() => Status = TemplateLifecycle.Retire(Status);
}
