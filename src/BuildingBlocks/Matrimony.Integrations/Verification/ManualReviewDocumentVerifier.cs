using Matrimony.Integrations.Abstractions.Verification;

namespace Matrimony.Integrations.Verification;

public sealed class ManualReviewDocumentVerifier : IIdentityDocumentVerifier
{
    public Task<IdentityDocumentResult> VerifyAsync(IdentityDocumentCheck check, CancellationToken cancellationToken) =>
        Task.FromResult(new IdentityDocumentResult("ManualReview", DocumentVerificationOutcome.NeedsManualReview, "No automatic verifier is configured."));
}
