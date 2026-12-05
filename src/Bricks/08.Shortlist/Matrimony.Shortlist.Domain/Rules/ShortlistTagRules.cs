using System.Text.RegularExpressions;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Rules;

public static partial class ShortlistTagRules
{
    public const int NameMaxLength = 40;

    public const int ColorMaxLength = 7;

    public const int DefaultMaxTagsPerMember = 30;

    public const int DefaultMaxTagsPerCandidate = 10;

    public static readonly IReadOnlyList<string> SystemTagNames = ["Family Approved", "Education", "Career", "Location", "Horoscope", "High Priority", "Review Later"];

    public static string NormalizeName(string? name) =>
        name.TrimToNull() switch
        {
            null => throw new BusinessRuleException("shortlist.tag_name_required", "Give the tag a name."),
            { Length: > NameMaxLength } => throw new BusinessRuleException("shortlist.tag_name_too_long", $"A tag name can be at most {NameMaxLength} characters."),
            var trimmed => trimmed,
        };

    public static string? NormalizeColor(string? color) =>
        color.TrimToNull() switch
        {
            null => null,
            var trimmed when ColorPattern().IsMatch(trimmed) => trimmed.ToUpperInvariant(),
            _ => throw new BusinessRuleException("shortlist.tag_invalid_color", "Use a colour like #B8893B."),
        };

    public static string EnsureUniqueName(IEnumerable<ShortlistTag> existing, string name, Guid? exceptTagId) =>
        existing.Any(tag => tag.Id != exceptTagId && string.Equals(tag.Name, name, StringComparison.OrdinalIgnoreCase))
            ? throw new BusinessRuleException("shortlist.tag_duplicate", $"You already have a tag called \"{name}\".")
            : name;

    public static void EnsureWithinMemberLimit(int customTagCount, int maximum)
    {
        if (customTagCount >= maximum)
        {
            throw new BusinessRuleException("shortlist.tag_limit_reached", $"You can create {maximum} tags. Delete one to add another.");
        }
    }

    public static void EnsureWithinCandidateLimit(int assignedCount, int maximum)
    {
        if (assignedCount >= maximum)
        {
            throw new BusinessRuleException("shortlist.tag_limit_reached", $"A saved profile can have {maximum} tags.");
        }
    }

    public static void EnsureEditable(ShortlistTag tag)
    {
        if (tag.IsSystemDefined)
        {
            throw new BusinessRuleException("shortlist.tag_system_defined", "Built-in tags can't be renamed or deleted.");
        }
    }

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex ColorPattern();
}
