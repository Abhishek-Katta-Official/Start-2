using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Events;

public sealed record MemberDomainEvent(
    string EventType,
    Guid MemberId,
    Guid MemberUserId,
    Guid? TargetUserId,
    IReadOnlyDictionary<string, string?> Data,
    DateTimeOffset OccurredOn) : IDomainEvent;
