using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class MemberBlockRules
{
    public const int MaximumReasonLength = 500;

    public static void EnsureCanBlock(Guid blockerUserId, Guid blockedUserId, string? reason)
    {
        if (blockerUserId == blockedUserId || blockedUserId == Guid.Empty) throw new BusinessRuleException("privacy.invalid_block", "Choose another member to block.");
        if (reason?.Length > MaximumReasonLength) throw new BusinessRuleException("privacy.invalid_block", $"The reason can be at most {MaximumReasonLength} characters.");
    }
}
