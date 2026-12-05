namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistActivityResponse(Guid Id, string Action, bool IsByOwner, string? Detail, DateTimeOffset OccurredOn);
