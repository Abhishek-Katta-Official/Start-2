namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberTagAssignmentResponse(Guid Id, Guid TagId, string? TagCode, string? TagName, DateTimeOffset AssignedOn, Guid AssignedByUserId, DateTimeOffset? RemovedOn, Guid? RemovedByUserId);
