namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberTagResponse(Guid Id, string Code, string Name, string? Description, string Category, bool IsSystemDefined, bool IsActive);
