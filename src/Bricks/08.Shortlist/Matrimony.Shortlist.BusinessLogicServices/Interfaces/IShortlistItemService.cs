using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistItemService
{
    Task<ShortlistItemsResponse> ListAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken);

    Task<ShortlistItemResponse> AddAsync(Guid ownerUserId, Guid actorUserId, Guid shortlistId, ShortlistItemRequest request, CancellationToken cancellationToken);

    Task<ShortlistItemResponse> UpdateAsync(Guid ownerUserId, Guid itemId, ShortlistItemUpdateRequest request, CancellationToken cancellationToken);

    Task RemoveAsync(Guid ownerUserId, Guid itemId, CancellationToken cancellationToken);

    Task<ShortlistItemsResponse> ReorderAsync(Guid ownerUserId, Guid shortlistId, ShortlistReorderRequest request, CancellationToken cancellationToken);
}
