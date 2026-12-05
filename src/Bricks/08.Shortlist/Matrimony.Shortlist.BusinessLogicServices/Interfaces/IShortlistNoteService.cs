using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Interfaces;

public interface IShortlistNoteService
{
    Task<IReadOnlyList<ShortlistNoteResponse>> ListAsync(Guid ownerUserId, Guid itemId, CancellationToken cancellationToken);

    Task<ShortlistNoteResponse> CreateAsync(Guid ownerUserId, Guid actorUserId, Guid itemId, ShortlistNoteRequest request, CancellationToken cancellationToken);

    Task<ShortlistNoteResponse> UpdateAsync(Guid ownerUserId, Guid actorUserId, Guid noteId, ShortlistNoteRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(Guid ownerUserId, Guid actorUserId, Guid noteId, CancellationToken cancellationToken);
}
