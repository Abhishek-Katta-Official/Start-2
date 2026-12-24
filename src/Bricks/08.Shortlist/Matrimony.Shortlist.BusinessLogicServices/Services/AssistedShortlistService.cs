using Matrimony.SharedKernel.Matchmaking;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Services;

public sealed class AssistedShortlistService(IShortlistService shortlists, IMatchmakerDelegationReader delegations) : IAssistedShortlistService
{
    public async Task<ShortlistResponse> ListAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken)
    {
        await RequireAsync(staffUserId, memberUserId, cancellationToken);
        return await shortlists.ListAsync(memberUserId, cancellationToken);
    }

    public async Task<ShortlistResponse> AddAsync(Guid staffUserId, Guid memberUserId, ShortlistEntryRequest request, CancellationToken cancellationToken)
    {
        await RequireAsync(staffUserId, memberUserId, cancellationToken);
        return await shortlists.AddAsync(memberUserId, staffUserId, request, cancellationToken);
    }

    public async Task<ShortlistResponse> RemoveAsync(Guid staffUserId, Guid memberUserId, Guid candidateUserId, CancellationToken cancellationToken)
    {
        await RequireAsync(staffUserId, memberUserId, cancellationToken);
        return await shortlists.RemoveAsync(memberUserId, staffUserId, candidateUserId, cancellationToken);
    }

    private Task RequireAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken) =>
        delegations.RequireAsync(staffUserId, memberUserId, DelegatedActions.ManageShortlist, cancellationToken);
}
