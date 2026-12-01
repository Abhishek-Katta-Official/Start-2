using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistRules
{
    public const int NoteMaxLength = 300;

    public static Guid EnsureNotSelf(Guid ownerUserId, Guid candidateUserId) =>
        ownerUserId != candidateUserId
            ? candidateUserId
            : throw new BusinessRuleException("shortlist.self", "You can't shortlist your own profile.");

    public static string? NormalizeNote(string? note) =>
        note.TrimToNull() is { Length: > NoteMaxLength }
            ? throw new BusinessRuleException("shortlist.note_too_long", $"The note can be at most {NoteMaxLength} characters.")
            : note.TrimToNull();

    public static void EnsureWithinLimit(int count, int limit, bool hasPaidPlan)
    {
        if (count >= limit)
        {
            throw new BusinessRuleException(
                hasPaidPlan ? "shortlist.full" : "shortlist.upgrade_required",
                hasPaidPlan ? $"Your shortlist is full ({limit} profiles). Remove one to add another." : $"Free members can shortlist {limit} profiles. Upgrade your plan to shortlist more.");
        }
    }

    public static int EnsureValidLimit(int limit, string label) =>
        limit is >= 1 and <= 10000
            ? limit
            : throw new BusinessRuleException("shortlist.invalid_limit", $"{label} must be between 1 and 10000.");
}
