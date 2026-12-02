namespace Matrimony.Member.DTOs.Requests;

public sealed record SaveSourceRequest(string Code, string Name, string? Description, int DisplayOrder, bool IsActive);
