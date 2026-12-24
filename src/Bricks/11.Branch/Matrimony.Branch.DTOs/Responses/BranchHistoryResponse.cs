namespace Matrimony.Branch.DTOs.Responses;

public sealed record BranchHistoryResponse(Guid Id, string Title, string? Reason, string? ActorName, DateTimeOffset OccurredOn);
