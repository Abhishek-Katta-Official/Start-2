using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IMemberShortlistService
{
    Task<IReadOnlyList<ShortlistSummaryResponse>> ListAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<ShortlistSummaryResponse> FindAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken);

    Task<ShortlistSummaryResponse> CreateAsync(Guid ownerUserId, Guid actorUserId, ShortlistListRequest request, CancellationToken cancellationToken);

    Task<ShortlistSummaryResponse> UpdateAsync(Guid ownerUserId, Guid shortlistId, ShortlistListRequest request, CancellationToken cancellationToken);

    Task<ShortlistSummaryResponse> ArchiveAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken);

    Task<ShortlistSummaryResponse> RestoreAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken);

    Task DeleteAsync(Guid ownerUserId, Guid shortlistId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistSummaryResponse>> ReorderAsync(Guid ownerUserId, ShortlistReorderRequest request, CancellationToken cancellationToken);
}
