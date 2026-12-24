namespace Matrimony.SharedKernel.Profiles;

public interface IProfileClaimReader
{
    Task<ProfileClaims?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileClaims>> ListAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken);
}
