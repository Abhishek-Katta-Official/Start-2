namespace Matrimony.SharedKernel.Matchmaking;

public interface IMatchmakerDelegationReader
{
    Task<bool> AllowsAsync(Guid staffUserId, Guid memberUserId, string action, CancellationToken cancellationToken);
}
