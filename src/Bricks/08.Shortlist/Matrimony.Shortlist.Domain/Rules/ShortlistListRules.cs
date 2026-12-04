using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistListRules
{
    public const string DefaultName = "My Shortlist";

    public const int NameMaxLength = 60;

    public const int DescriptionMaxLength = 300;

    public const int DefaultMaxShortlists = 10;

    public static string NormalizeName(string? name) =>
        name.TrimToNull() switch
        {
            null => throw new BusinessRuleException("shortlist.name_required", "Give the shortlist a name."),
            { Length: > NameMaxLength } => throw new BusinessRuleException("shortlist.name_too_long", $"The name can be at most {NameMaxLength} characters."),
            var trimmed => trimmed,
        };

    public static string? NormalizeDescription(string? description) =>
        description.TrimToNull() is { Length: > DescriptionMaxLength }
            ? throw new BusinessRuleException("shortlist.description_too_long", $"The description can be at most {DescriptionMaxLength} characters.")
            : description.TrimToNull();

    public static string EnsureUniqueName(IEnumerable<MemberShortlist> existing, string name, Guid? exceptShortlistId) =>
        existing.Any(shortlist => shortlist.Id != exceptShortlistId && string.Equals(shortlist.Name, name, StringComparison.OrdinalIgnoreCase))
            ? throw new BusinessRuleException(ShortlistErrors.DuplicateNameCode, $"You already have a shortlist called \"{name}\".")
            : name;

    public static void EnsureWithinListLimit(int activeCount, int maximum)
    {
        if (activeCount >= maximum)
        {
            throw new BusinessRuleException("shortlist.limit_reached", $"You can keep {maximum} active shortlists. Archive one to create another.");
        }
    }

    public static int EnsureValidMaximum(int maximum) =>
        maximum is >= 1 and <= 100
            ? maximum
            : throw new BusinessRuleException("shortlist.invalid_limit", "The number of shortlists per member must be between 1 and 100.");
}
