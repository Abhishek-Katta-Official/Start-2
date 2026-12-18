using System.Text.RegularExpressions;

namespace Matrimony.Notification.Domain.Rules;

public static class PlaceholderParser
{
    private static readonly Regex Placeholder = new(@"\{\{\s*([^{}]*?)\s*\}\}", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));

    public static IReadOnlyList<string> FindNames(params string?[] texts) =>
        texts.OfType<string>().SelectMany(text => Placeholder.Matches(text).Select(match => match.Groups[1].Value)).Distinct(StringComparer.Ordinal).ToList();

    public static string Fill(string text, IReadOnlyDictionary<string, string> variables, Func<string, string> encode) =>
        Placeholder.Replace(text, match => encode(variables.GetValueOrDefault(match.Groups[1].Value) ?? string.Empty));
}
