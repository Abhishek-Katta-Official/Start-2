namespace Matrimony.SharedKernel.Matchmaking;

public interface IAssistedMemberCorrector
{
    Task CorrectAsync(Guid memberUserId, Guid? matchmakerId, CancellationToken cancellationToken);
}
