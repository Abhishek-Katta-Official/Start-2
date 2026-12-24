namespace Matrimony.SharedKernel.Branches;

public interface IBranchEventSubscriber
{
    Task HandleAsync(BranchEventEnvelope branchEvent, CancellationToken cancellationToken);
}
