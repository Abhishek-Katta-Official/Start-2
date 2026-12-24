using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IAssistedShortlistService
{
    Task<ShortlistResponse> ListAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken);

    Task<ShortlistResponse> AddAsync(Guid staffUserId, Guid memberUserId, ShortlistEntryRequest request, CancellationToken cancellationToken);

    Task<ShortlistResponse> RemoveAsync(Guid staffUserId, Guid memberUserId, Guid candidateUserId, CancellationToken cancellationToken);
}
