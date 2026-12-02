namespace Matrimony.SharedKernel.Authorization;

public interface IStaffScopeReader
{
    Task<StaffScope> ReadAsync(Guid userId, CancellationToken cancellationToken);
}
