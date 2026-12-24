namespace Matrimony.SharedKernel.Matchmaking;

public interface IMatchmakerDirectory
{
    Task<Guid?> FindUserIdAsync(Guid matchmakerId, CancellationToken cancellationToken);
}
