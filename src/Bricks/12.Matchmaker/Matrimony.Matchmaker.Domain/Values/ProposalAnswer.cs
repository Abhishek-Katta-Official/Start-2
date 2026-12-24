namespace Matrimony.Matchmaker.Domain.Values;

public sealed record ProposalAnswer(Guid ActorUserId, bool IsInterested, string? ReasonCode, string? Note);
