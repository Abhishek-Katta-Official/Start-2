using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class BranchRecorder(IBranchHistoryRepository history, IBranchOutboxRepository outbox, TimeProvider timeProvider)
{
    public DateTimeOffset Now => timeProvider.GetUtcNow();

    public BranchChange For(Guid? actorUserId, string? reason = null) => new(actorUserId, Now, reason);

    public void Record(BureauBranch branch, string action, BranchChange change) =>
        history.Add(BranchHistoryEntry.Record(branch.Id, action, change));

    public void Raise(string eventType, BureauBranch branch, BranchChange change) =>
        outbox.Add(BranchOutboxMessage.Create(eventType, branch, change));

    public void Raise(string eventType, BranchTransfer transfer, BranchChange change) =>
        outbox.Add(BranchOutboxMessage.Create(eventType, transfer, change));
}
