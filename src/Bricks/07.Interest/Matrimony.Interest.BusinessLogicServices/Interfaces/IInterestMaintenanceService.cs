namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IInterestMaintenanceService
{
    Task<int> ExpireDueAsync(CancellationToken cancellationToken);

    Task<int> RemindDueAsync(CancellationToken cancellationToken);

    Task<int> SweepBlockedAsync(CancellationToken cancellationToken);

    Task<int> BackfillConnectionsAsync(CancellationToken cancellationToken);
}
