using System.Text.RegularExpressions;

namespace Matrimony.Notification.Domain.Rules;

public static class NotificationDeepLinkRules
{
    public const string IdentifierPlaceholder = "{id}";

    private const string IdentifierExpression = "[A-Za-z0-9-]{1,64}";

    public static bool IsAllowed(NotificationTypeDefinition definition, string? deepLink) =>
        deepLink is null || definition.DeepLinkPatterns.Any(pattern => Matches(pattern, deepLink));

    public static bool Matches(string pattern, string deepLink) =>
        Regex.IsMatch(deepLink, ToExpression(pattern), RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));

    private static string ToExpression(string pattern) =>
        $"^{string.Join('/', pattern.Split('/').Select(segment => segment == IdentifierPlaceholder ? IdentifierExpression : Regex.Escape(segment)))}$";
}
