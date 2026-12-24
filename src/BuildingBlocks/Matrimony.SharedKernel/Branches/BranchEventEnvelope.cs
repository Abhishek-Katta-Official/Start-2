namespace Matrimony.SharedKernel.Branches;

public sealed record BranchEventEnvelope(Guid EventId, string EventType, Guid TenantId, Guid BranchId, Guid? MemberUserId, Guid? ActorUserId, Guid SubjectId, DateTimeOffset OccurredOn);
