using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistNoteRules
{
    public const int DefaultMaxLength = 1000;

    public const int StorageMaxLength = 4000;

    public const int DefaultMaxNotesPerCandidate = 20;

    public static string NormalizeText(string? text, int maxLength) =>
        text.TrimToNull() switch
        {
            null => throw new BusinessRuleException("shortlist.note_required", "Write something in the note."),
            { Length: var length } when length > maxLength => throw new BusinessRuleException("shortlist.note_limit_exceeded", $"A note can be at most {maxLength} characters."),
            var trimmed => trimmed,
        };

    public static void EnsureWithinCount(int existingCount, int maximum)
    {
        if (existingCount >= maximum)
        {
            throw new BusinessRuleException("shortlist.note_limit_exceeded", $"You can keep {maximum} notes per saved profile. Delete one to add another.");
        }
    }
}
