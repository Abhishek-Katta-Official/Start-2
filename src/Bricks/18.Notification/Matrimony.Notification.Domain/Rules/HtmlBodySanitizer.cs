using System.Text.RegularExpressions;

namespace Matrimony.Notification.Domain.Rules;

public static class HtmlBodySanitizer
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(200);

    private static readonly Regex[] Removals =
    [
        new(@"<\s*(script|style|iframe|object|embed)\b[\s\S]*?(<\s*/\s*\1\s*>|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout),
        new(@"\s+on[a-z]+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout),
        new(@"(javascript|vbscript|data)\s*:", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, Timeout),
    ];

    public static string Sanitize(string html) => Removals.Aggregate(html, (current, removal) => removal.Replace(current, string.Empty));

    public static bool IsSafe(string html) => Sanitize(html) == html;
}
