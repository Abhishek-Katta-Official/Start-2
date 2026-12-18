using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests;

public sealed class NotificationTemplateTests
{
    [Fact]
    public void Revise_OnAPublishedTemplate_IsRefused()
    {
        var template = TemplateTestData.Published("interest.received", DeliveryChannel.InApp);
        var exception = Assert.Throws<BusinessRuleException>(() => template.Revise(new TemplateText("New", "New body", [])));
        Assert.Equal(NotificationOutcomeCodes.TemplateImmutable, exception.Code);
    }

    [Fact]
    public void Revise_OnADraft_ChangesTheText()
    {
        var template = TemplateTestData.Draft("interest.received", DeliveryChannel.InApp);
        template.Revise(new TemplateText("New", "New body", ["interestId"]));
        Assert.Equal(("New", "New body", "interestId"), (template.SubjectTemplate, template.BodyTemplate, Assert.Single(template.ToText().AllowedVariables)));
    }

    [Fact]
    public void Publish_Twice_IsRefusedAndRetireNeedsPublished()
    {
        var template = TemplateTestData.Published("interest.received", DeliveryChannel.InApp);
        Assert.Throws<BusinessRuleException>(() => template.Publish(NotificationTestData.Now));
        template.Retire();
        Assert.Throws<BusinessRuleException>(template.Retire);
    }

    [Fact]
    public void SelectPublished_IgnoresDraftAndRetiredVersions()
    {
        var retired = TemplateTestData.Published("interest.received", DeliveryChannel.InApp, version: 1);
        retired.Retire();
        var templates = new[] { retired, TemplateTestData.Published("interest.received", DeliveryChannel.InApp, version: 2), TemplateTestData.Draft("interest.received", DeliveryChannel.InApp, version: 3) };
        Assert.Equal(2, TemplateSelector.SelectPublished(templates, DeliveryChannel.InApp, "ta-IN")!.Version);
    }

    [Fact]
    public void SelectPublished_PrefersTheRecipientLocale()
    {
        var templates = new[] { TemplateTestData.Published("interest.received", DeliveryChannel.InApp), TemplateTestData.Published("interest.received", DeliveryChannel.InApp, locale: "te-IN") };
        Assert.Equal("te-IN", TemplateSelector.SelectPublished(templates, DeliveryChannel.InApp, "te-IN")!.Locale);
    }
}
