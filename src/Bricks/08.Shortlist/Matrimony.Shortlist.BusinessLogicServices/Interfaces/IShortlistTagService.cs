using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistTagService
{
    Task<IReadOnlyList<ShortlistTagResponse>> ListAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<ShortlistTagResponse> CreateAsync(Guid ownerUserId, ShortlistTagRequest request, CancellationToken cancellationToken);

    Task<ShortlistTagResponse> UpdateAsync(Guid ownerUserId, Guid tagId, ShortlistTagRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(Guid ownerUserId, Guid tagId, CancellationToken cancellationToken);

    Task<ShortlistItemResponse> AssignAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, Guid tagId, CancellationToken cancellationToken);

    Task<ShortlistItemResponse> UnassignAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, Guid tagId, CancellationToken cancellationToken);
}
