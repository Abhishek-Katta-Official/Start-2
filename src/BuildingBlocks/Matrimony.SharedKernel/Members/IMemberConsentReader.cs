namespace Matrimony.SharedKernel.Members;

public interface IMemberConsentReader
{
    Task<IReadOnlyList<string>> ListActiveConsentsAsync(Guid memberUserId, CancellationToken cancellationToken);
}
