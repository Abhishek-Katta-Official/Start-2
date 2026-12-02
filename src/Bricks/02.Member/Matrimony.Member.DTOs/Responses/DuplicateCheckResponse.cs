namespace Matrimony.Member.DTOs.Responses;

public sealed record DuplicateCheckResponse(bool HasPotentialDuplicates, IReadOnlyList<DuplicateCandidateResponse> Candidates);
