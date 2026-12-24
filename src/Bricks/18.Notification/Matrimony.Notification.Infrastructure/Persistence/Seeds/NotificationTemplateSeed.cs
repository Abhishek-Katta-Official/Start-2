using System.Text.Json;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Notification.Infrastructure.Persistence.Seeds;

public static class NotificationTemplateSeed
{
    public const int SeedVersion = 1;

    public static object[] Create() =>
        NotificationTypeCatalogue.All.SelectMany(definition => CreateForWording(NotificationWordingCatalogue.Require(definition.Code), definition.AllowedVariables))
            .Concat(NotificationWordingCatalogue.Grouped.SelectMany(wording => CreateForWording(wording, ContentRequest.GroupedVariables)))
            .ToArray();

    private static IEnumerable<object> CreateForWording(NotificationWording wording, IReadOnlyList<string> allowedVariables) =>
    [
        Row(wording.Code, DeliveryChannel.InApp, wording.ToInAppText(allowedVariables)),
        Row(wording.Code, DeliveryChannel.Email, wording.ToEmailText(allowedVariables)),
        Row(wording.Code, DeliveryChannel.Sms, wording.ToSmsText(allowedVariables)),
        Row(wording.Code, DeliveryChannel.Push, wording.ToPushText(allowedVariables)),
    ];

    private static object Row(string code, DeliveryChannel channel, TemplateText text) =>
        new
        {
            Id = $"notification-template:{code}:{channel}:{NotificationTemplate.DefaultLocale}:{SeedVersion}".ToDeterministicGuid(),
            TemplateCode = code, Channel = channel, Locale = NotificationTemplate.DefaultLocale, Version = SeedVersion,
            Status = NotificationTemplateStatus.Published, SubjectTemplate = text.Subject, BodyTemplate = text.Body,
            AllowedVariablesJson = JsonSerializer.Serialize(text.AllowedVariables), EffectiveFrom = (DateTimeOffset?)SeedIdentifiers.SeededOn,
            CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false,
        };
}
