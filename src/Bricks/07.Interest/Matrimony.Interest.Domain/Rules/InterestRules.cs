using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestRules
{
    public const int MessageMaxLength = 500;

    public static Guid EnsureDifferentMembers(Guid senderUserId, Guid receiverUserId) =>
        senderUserId != receiverUserId
            ? receiverUserId
            : throw new BusinessRuleException("interest.to_self", "You can't send an interest to yourself.");

    public static string? NormalizeMessage(string? message) =>
        message.TrimToNull() is { Length: > MessageMaxLength }
            ? throw new BusinessRuleException("interest.message_too_long", $"The message can be at most {MessageMaxLength} characters.")
            : message.TrimToNull();

    public static void EnsureParticipant(Guid expectedUserId, Guid actingUserId, string action)
    {
        if (expectedUserId != actingUserId)
        {
            throw new BusinessRuleException("interest.not_participant", $"Only the {action} of this interest can do that.");
        }
    }

    public static void EnsureAwaitingReply(InterestRequestStatus status, DateTimeOffset expiresOn, DateTimeOffset now)
    {
        if (status != InterestRequestStatus.Sent || expiresOn <= now)
        {
            throw new BusinessRuleException("interest.not_awaiting_reply", "This interest is no longer waiting for a reply.");
        }
    }
}
