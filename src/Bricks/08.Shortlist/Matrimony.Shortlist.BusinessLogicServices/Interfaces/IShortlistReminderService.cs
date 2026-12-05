using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistReminderService
{
    Task<IReadOnlyList<ShortlistReminderResponse>> ListAsync(Guid ownerUserId, bool includeClosed, CancellationToken cancellationToken);

    Task<ShortlistReminderResponse> CreateAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, ShortlistReminderRequest request, CancellationToken cancellationToken);

    Task<ShortlistReminderResponse> UpdateAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, ShortlistReminderRequest request, CancellationToken cancellationToken);

    Task<ShortlistReminderResponse> CompleteAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, CancellationToken cancellationToken);

    Task<ShortlistReminderResponse> DismissAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, CancellationToken cancellationToken);

    Task CancelAsync(Guid ownerUserId, Guid actorUserId, Guid reminderId, CancellationToken cancellationToken);
}
