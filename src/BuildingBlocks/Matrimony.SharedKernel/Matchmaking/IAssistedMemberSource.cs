namespace Matrimony.SharedKernel.Matchmaking;

public interface IAssistedMemberSource
{
    Task<IReadOnlyList<AssistedMember>> ListAsync(CancellationToken cancellationToken);
}
