namespace Matrimony.Matchmaker.DTOs.Requests;

public sealed record AnswerProposalRequest(bool? IsInterested, string? ReasonCode, string? Note);
