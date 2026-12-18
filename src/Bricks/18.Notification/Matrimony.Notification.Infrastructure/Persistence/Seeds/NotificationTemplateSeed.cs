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
        NotificationTypeCatalogue.All.SelectMany(definition => CreateForType(definition, NotificationWordingCatalogue.Require(definition.Code))).ToArray();

    private static IEnumerable<object> CreateForType(NotificationTypeDefinition definition, NotificationWording wording) =>
    [
        Row(definition.Code, DeliveryChannel.InApp, wording.ToInAppText(definition.AllowedVariables)),
        Row(definition.Code, DeliveryChannel.Email, wording.ToEmailText(definition.AllowedVariables)),
        Row(definition.Code, DeliveryChannel.Sms, wording.ToSmsText(definition.AllowedVariables)),
        Row(definition.Code, DeliveryChannel.Push, wording.ToPushText(definition.AllowedVariables)),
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
