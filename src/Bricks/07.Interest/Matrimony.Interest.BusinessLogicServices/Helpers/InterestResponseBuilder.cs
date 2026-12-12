using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestResponseBuilder(InterestPeople people, InterestPolicyReader policies, IInterestConnectionRepository connections, InterestConnectionViews views, InterestClock clock)
{
    public async Task<InterestDetailResponse> BuildDetailAsync(InterestRequest interest, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var profiles = await people.MapOneAsync(interest.OtherMember(viewerUserId), cancellationToken);
        var settings = (await policies.ReadForMemberAsync(viewerUserId, cancellationToken)).Settings;
        var connection = interest.ConnectionId is { } connectionId ? await connections.FindAsync(connectionId, cancellationToken) : null;
        var capabilities = await views.ReadCapabilitiesAsync(connection, viewerUserId, cancellationToken);
        return new(
            interest.MapToResponse(viewerUserId, profiles, InterestAvailableActions.For(interest, viewerUserId, settings, clock.Now)),
            interest.MapToMessages(viewerUserId),
            interest.MapToHistory(viewerUserId),
            interest.DescribeVisibleReply(viewerUserId),
            interest.DescribeDeclineReason(viewerUserId),
            connection?.MapToResponse(viewerUserId, profiles, capabilities),
            capabilities.MapToNextActions());
    }
}
