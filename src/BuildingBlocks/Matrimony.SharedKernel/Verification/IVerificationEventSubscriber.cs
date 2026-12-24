namespace Matrimony.SharedKernel.Verification;

public interface IVerificationEventSubscriber
{
    Task HandleAsync(VerificationEventEnvelope verificationEvent, CancellationToken cancellationToken);
}
