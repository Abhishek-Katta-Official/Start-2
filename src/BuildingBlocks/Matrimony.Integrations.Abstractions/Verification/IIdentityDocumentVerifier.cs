namespace Matrimony.Integrations.Abstractions.Verification;

public interface IIdentityDocumentVerifier
{
    Task<IdentityDocumentResult> VerifyAsync(IdentityDocumentCheck check, CancellationToken cancellationToken);
}
