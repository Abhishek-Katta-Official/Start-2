namespace Matrimony.Verification.Domain.Repositories;

public interface IVerificationNumberSequence
{
    Task<string> NextAsync(CancellationToken cancellationToken);
}
