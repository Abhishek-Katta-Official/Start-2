using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestInboxReader(
    IInterestRequestRepository interests,
    IInterestConnectionRepository connections,
    InterestPeople people,
    InterestPolicyReader policies,
    InterestSummaryReader summaries,
    InterestConnectionViews views,
    InterestClock clock)
{
    public const int InboxSize = 200;

    public async Task<InterestInboxResponse> ReadAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var page = await interests.ListForMemberAsync(new InterestListQuery(memberUserId, null, [], 0, InboxSize), cancellationToken);
        var profiles = await people.MapAllAsync(cancellationToken);
        var settings = (await policies.ReadForMemberAsync(memberUserId, cancellationToken)).Settings;
        var connectionViews = await views.MapAsync(await connections.ListForMemberAsync(memberUserId, cancellationToken), memberUserId, profiles, cancellationToken);
        return page.Items.MapToResponses(memberUserId, profiles, settings, clock.Now).MapToInbox(connectionViews, await summaries.ReadAsync(memberUserId, settings, cancellationToken));
    }

    public async Task<InterestPageResponse> ReadPageAsync(InterestListQuery query, int page, CancellationToken cancellationToken)
    {
        var result = await interests.ListForMemberAsync(query, cancellationToken);
        var settings = (await policies.ReadForMemberAsync(query.MemberUserId, cancellationToken)).Settings;
        return result.Items.MapToResponses(query.MemberUserId, await people.MapAllAsync(cancellationToken), settings, clock.Now).MapToPage(result.TotalCount, page, query.Take);
    }
}
