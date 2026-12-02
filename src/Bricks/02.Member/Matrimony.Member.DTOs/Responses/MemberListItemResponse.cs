namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberListItemResponse(Guid Id, Guid PublicId, Guid UserId, string MemberNumber, string MemberType, string Status, string? RegistrationChannel, string? SourceCode, Guid? TenantId, Guid? BranchId, DateTimeOffset RegisteredOn, Guid? PrimaryManagerUserId, bool IsTestRecord);
