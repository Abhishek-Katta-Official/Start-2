namespace Matrimony.Member.DTOs.Responses;

public sealed record DuplicateCandidateResponse(string Reason, string? MemberNumber, string? Status, bool IsVisible);
