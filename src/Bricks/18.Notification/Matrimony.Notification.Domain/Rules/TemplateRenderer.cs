using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class TemplateRenderer
{
    public static RenderedText Render(DeliveryChannel channel, TemplateText text, IReadOnlyDictionary<string, string> variables)
    {
        TemplateVariableRules.EnsureKnown(text.AllowedVariables, variables.Keys, PlaceholderParser.FindNames(text.Subject, text.Body));
        var subject = text.Subject is null ? null : PlaceholderParser.Fill(text.Subject, variables, ChannelEncoder.EncodePlain);
        var body = PlaceholderParser.Fill(text.Body, variables, value => ChannelEncoder.Encode(channel, value));
        return new RenderedText(subject, ChannelEncoder.FinishBody(channel, body));
    }
}
