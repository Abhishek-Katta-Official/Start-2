namespace Matrimony.SharedKernel.Matchmaking;

public interface IMatchmakerAssigner
{
    Task EnsureAssignableAsync(MatchmakerAssignmentCommand command, CancellationToken cancellationToken);

    Task AssignAsync(MatchmakerAssignmentCommand command, CancellationToken cancellationToken);

    Task ReleaseAsync(Guid memberUserId, Guid actorUserId, CancellationToken cancellationToken);
}
