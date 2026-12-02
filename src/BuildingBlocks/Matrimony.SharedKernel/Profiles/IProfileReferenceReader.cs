namespace Matrimony.SharedKernel.Profiles;

public interface IProfileReferenceReader
{
    Task<Guid?> FindProfileIdAsync(Guid ownerUserId, CancellationToken cancellationToken);
}
