using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestRules
{
    public static Guid EnsureDifferentMembers(Guid senderUserId, Guid receiverUserId) =>
        senderUserId != receiverUserId
            ? receiverUserId
            : throw new BusinessRuleException("interest.self_request", "You can't send an interest to yourself.");

    public static void EnsureActsFor(Guid expectedMemberUserId, InterestActor? actor, string role)
    {
        if (actor is not null && actor.Source != Enums.InterestSource.Admin && actor.MemberUserId != expectedMemberUserId) throw InterestErrors.NotAuthorized(role);
    }

    public static void EnsureNotExpired(DateTimeOffset expiresOn, DateTimeOffset now)
    {
        if (expiresOn <= now) throw InterestErrors.Expired();
    }

    public static string EnsureReason(string? reason) =>
        string.IsNullOrWhiteSpace(reason) ? throw new BusinessRuleException("interest.reason_required", "Give a reason for this action.") : reason.Trim();
}
