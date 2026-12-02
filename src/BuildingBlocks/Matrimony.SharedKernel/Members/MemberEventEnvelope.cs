namespace Matrimony.SharedKernel.Members;

public sealed record MemberEventEnvelope(
    Guid EventId,
    string EventType,
    Guid MemberId,
    Guid MemberUserId,
    Guid? TargetUserId,
    string Payload,
    DateTimeOffset OccurredOn);
