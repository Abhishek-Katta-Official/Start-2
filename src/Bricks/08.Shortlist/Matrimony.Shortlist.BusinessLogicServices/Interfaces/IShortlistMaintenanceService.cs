namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistMaintenanceService
{
    Task<int> SendDueRemindersAsync(CancellationToken cancellationToken);

    Task ForgetMemberAsync(Guid memberUserId, CancellationToken cancellationToken);
}
