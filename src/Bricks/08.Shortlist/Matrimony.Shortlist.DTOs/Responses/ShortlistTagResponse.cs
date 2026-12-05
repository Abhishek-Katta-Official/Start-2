namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistTagResponse(Guid Id, string Name, string? Color, bool IsSystemDefined);
