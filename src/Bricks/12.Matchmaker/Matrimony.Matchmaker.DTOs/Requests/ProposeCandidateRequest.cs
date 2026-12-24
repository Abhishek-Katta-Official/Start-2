namespace Matrimony.Matchmaker.DTOs.Requests;

public sealed record ProposeCandidateRequest(Guid CandidateUserId, string? Reason);
