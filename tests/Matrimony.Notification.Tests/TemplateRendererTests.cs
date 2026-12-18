using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests;

public sealed class TemplateRendererTests
{
    private static readonly TemplateText Greeting = new("Hello {{displayName}}", "<p>{{displayName}} sent you an interest.</p>", ["displayName"]);

    [Fact]
    public void Render_FillsKnownVariables()
    {
        var rendered = TemplateRenderer.Render(DeliveryChannel.InApp, Greeting, Values("Priya"));
        Assert.Equal(("Hello Priya", "<p>Priya sent you an interest.</p>"), (rendered.Subject, rendered.Body));
    }

    [Fact]
    public void Render_RefusesARequestVariableTheTemplateDoesNotAllow()
    {
        var variables = new Dictionary<string, string> { ["displayName"] = "Priya", ["phone"] = "9000000000" };
        var exception = Assert.Throws<BusinessRuleException>(() => TemplateRenderer.Render(DeliveryChannel.InApp, Greeting, variables));
        Assert.Equal(NotificationOutcomeCodes.UnknownVariable, exception.Code);
    }

    [Theory]
    [InlineData("{{secret}}")]
    [InlineData("{{displayName.Length}}")]
    [InlineData("{{#each items}}x{{/each}}")]
    public void Render_RefusesPlaceholdersOutsideTheAllowlist(string body)
    {
        var exception = Assert.Throws<BusinessRuleException>(() => TemplateRenderer.Render(DeliveryChannel.InApp, Greeting with { Body = body }, Values("Priya")));
        Assert.Equal(NotificationOutcomeCodes.UnknownVariable, exception.Code);
    }

    [Fact]
    public void Render_ForEmail_HtmlEncodesValuesAndPassesTheSanitizer()
    {
        var rendered = TemplateRenderer.Render(DeliveryChannel.Email, Greeting, Values("<script>alert(1)</script><img src=x onerror=alert(1)>"));
        Assert.Contains("&lt;script&gt;", rendered.Body);
        Assert.DoesNotContain("<script", rendered.Body);
        Assert.True(HtmlBodySanitizer.IsSafe(rendered.Body));
    }

    [Theory]
    [InlineData(DeliveryChannel.Sms, ChannelEncoder.SmsBodyLimit)]
    [InlineData(DeliveryChannel.Push, ChannelEncoder.PushBodyLimit)]
    public void Render_CutsSmsAndPushBodies(DeliveryChannel channel, int limit)
    {
        var rendered = TemplateRenderer.Render(channel, Greeting with { Body = "{{displayName}}" }, Values(new string('a', 500)));
        Assert.Equal(limit, rendered.Body.Length);
    }

    [Fact]
    public void Sanitize_RemovesScriptsHandlersAndScriptUrls()
    {
        var sanitized = HtmlBodySanitizer.Sanitize("<p onclick=\"x()\">Hi</p><script>bad()</script><a href=\"javascript:bad()\">x</a>");
        Assert.Equal("<p>Hi</p><a href=\"bad()\">x</a>", sanitized);
    }

    private static Dictionary<string, string> Values(string displayName) => new() { ["displayName"] = displayName };
}
