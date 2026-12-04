using Matrimony.SharedKernel.Members;

namespace Matrimony.Interest.Domain.Values;

public sealed record InterestOpening(string InterestNumber, Guid ReceiverUserId, string? Message, MemberPlacement Placement, EffectiveInterestPolicy Policy, string? IdempotencyKey);
