namespace Matrimony.SharedKernel.Matchmaking;

public interface IMatchmakerEventSubscriber
{
    Task HandleAsync(MatchmakerEventEnvelope matchmakerEvent, CancellationToken cancellationToken);
}
