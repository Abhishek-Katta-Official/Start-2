using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Matching.Domain.Rules;

public static class MatchOverrideRules
{
    public static string RequireNote(string? note) =>
        note.TrimToNull() ?? throw new BusinessRuleException("matching.note_required", "Add a note explaining why you are adding or removing this candidate.");

    public static Guid EnsureDifferentMember(Guid memberUserId, Guid candidateUserId) =>
        memberUserId != candidateUserId
            ? candidateUserId
            : throw new BusinessRuleException("matching.same_member", "A member cannot be matched with themselves.");
}
