namespace Matrimony.Integrations.Abstractions.Verification;

public sealed record IdentityDocumentResult(string Provider, DocumentVerificationOutcome Outcome, string? Reason);
