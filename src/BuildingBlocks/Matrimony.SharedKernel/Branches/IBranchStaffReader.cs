namespace Matrimony.SharedKernel.Branches;

public interface IBranchStaffReader
{
    Task<IReadOnlyList<BranchStaffMember>> ListAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken);
}
