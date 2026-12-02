namespace Matrimony.Member.DTOs.Requests;

public sealed record SaveTagRequest(string Code, string Name, string? Description, string Category, bool IsActive);
