namespace Matrimony.SharedKernel.Profiles;

public interface IProfileClaimReader
{
    Task<ProfileClaims?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken);
}
