using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class NotificationTypeCatalogueTests
{
    private static readonly string[] SecretCodes =
        [NotificationTemplateCodes.SignInOtp, NotificationTemplateCodes.ContactVerification, NotificationTemplateCodes.PasswordReset, NotificationTemplateCodes.TenantInvitation];

    [Fact]
    public void Catalogue_HoldsNoSecretBearingType()
    {
        Assert.All(SecretCodes, code => Assert.Null(NotificationTypeCatalogue.Find(code)));
    }

    [Fact]
    public void Catalogue_CoversEveryNonSecretTemplateCode()
    {
        var codes = typeof(NotificationTemplateCodes).GetFields().Select(field => (string)field.GetValue(null)!).Except(SecretCodes);
        Assert.All(codes, code => Assert.NotNull(NotificationTypeCatalogue.Find(code)));
    }

    [Fact]
    public void Catalogue_GivesEveryTypeAnInAppChannelAndADeepLinkPattern()
    {
        Assert.All(NotificationTypeCatalogue.All, definition => Assert.Contains(DeliveryChannel.InApp, definition.DefaultChannels));
        Assert.All(NotificationTypeCatalogue.All, definition => Assert.NotEmpty(definition.DeepLinkPatterns));
    }

    [Fact]
    public void Catalogue_CodesAreUnique()
    {
        Assert.Equal(NotificationTypeCatalogue.All.Count, NotificationTypeCatalogue.All.Select(definition => definition.Code).Distinct().Count());
    }
}
