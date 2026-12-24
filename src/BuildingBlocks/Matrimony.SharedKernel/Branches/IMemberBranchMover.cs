namespace Matrimony.SharedKernel.Branches;

public interface IMemberBranchMover
{
    Task MoveAsync(MemberBranchMove move, CancellationToken cancellationToken);
}
