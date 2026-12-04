using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Mappers;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class ShortlistService(IMemberShortlistRepository shortlists, IShortlistEntryRepository entries, ShortlistAdder adder, ShortlistReader reader) : IShortlistService
{
    public Task<ShortlistResponse> ListAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        reader.ReadAsync(ownerUserId, cancellationToken);

    public async Task<ShortlistResponse> AddAsync(Guid ownerUserId, Guid actorUserId, ShortlistEntryRequest request, CancellationToken cancellationToken)
    {
        await adder.AddOrUpdateNoteAsync(ownerUserId, actorUserId, request, cancellationToken);
        return await reader.ReadAsync(ownerUserId, cancellationToken);
    }

    public async Task<ShortlistResponse> RemoveAsync(Guid ownerUserId, Guid candidateUserId, CancellationToken cancellationToken)
    {
        if (await shortlists.FindDefaultAsync(ownerUserId, cancellationToken) is { } shortlist
            && await entries.FindInShortlistAsync(shortlist.Id, candidateUserId, cancellationToken) is { } entry)
        {
            entries.Remove(entry);
            await entries.SaveChangesAsync(cancellationToken);
        }
        return await reader.ReadAsync(ownerUserId, cancellationToken);
    }

    public async Task<ShortlistEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await entries.ListAsync(cancellationToken)).MapToStatisticsResponse();
}
