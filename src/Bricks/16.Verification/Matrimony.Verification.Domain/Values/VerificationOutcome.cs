using Matrimony.Verification.Domain.Enums;

namespace Matrimony.Verification.Domain.Values;

public sealed record VerificationOutcome(VerificationDecision Decision, Guid ReviewerUserId, string? ReasonCode, string? RestrictedNotes, DateTimeOffset DecidedOn);
