namespace Matrimony.Matchmaker.Domain.Repositories;

public interface IMatchmakerMemberEraser
{
    Task EraseAsync(Guid memberUserId, CancellationToken cancellationToken);
}
