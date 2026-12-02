namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberSourceResponse(Guid Id, string Code, string Name, string? Description, bool IsSystemDefined, bool IsActive, int DisplayOrder);
