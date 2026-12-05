using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistService
{
    Task<ShortlistResponse> ListAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<ShortlistResponse> AddAsync(Guid ownerUserId, Guid actorUserId, ShortlistEntryRequest request, CancellationToken cancellationToken);

    Task<ShortlistResponse> RemoveAsync(Guid ownerUserId, Guid actorUserId, Guid candidateUserId, CancellationToken cancellationToken);

    Task<ShortlistEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
