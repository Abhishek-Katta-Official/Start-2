namespace Matrimony.SharedKernel.Branches;

public interface IBranchWorkCounter
{
    Task<IReadOnlyList<BranchWorkCount>> CountAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken);
}
