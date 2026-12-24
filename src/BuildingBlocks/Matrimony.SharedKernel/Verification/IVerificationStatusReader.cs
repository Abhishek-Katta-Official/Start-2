namespace Matrimony.SharedKernel.Verification;

public interface IVerificationStatusReader
{
    Task<IReadOnlyDictionary<Guid, IReadOnlyList<VerifiedAttribute>>> ListCurrentAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken);
}
