using System.Text.Json;
using Matrimony.SharedKernel;

namespace Matrimony.Admin.Domain.Rules;

public static class ConfigurationRules
{
    public const int MaximumContentLength = 65_536;

    public static readonly IReadOnlyList<string> Areas = ["portal-ui", "permissions", "preference-profiles", "preference-allocations"];

    public static string RequireArea(string area) =>
        Areas.Contains(area) ? area : throw new BusinessRuleException("configuration.unknown_area", $"Unknown configuration area '{area}'.", Areas);

    public static string RequireContent(string content)
    {
        if (content.Length > MaximumContentLength)
        {
            throw new BusinessRuleException("configuration.too_large", "This configuration is too large to save.");
        }

        using var document = JsonDocument.Parse(content);
        return content;
    }
}
