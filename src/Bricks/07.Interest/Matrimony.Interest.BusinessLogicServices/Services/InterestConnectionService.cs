using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestConnectionService(
    InterestAccessGuard access,
    InterestSafetyEnforcer safety,
    IInterestConnectionRepository connections,
    InterestLoader loader,
    InterestPeople people,
    InterestConnectionViews views,
    InterestEventWriter events,
    InterestAuditWriter audits,
    InterestCommitter committer,
    InterestClock clock) : IInterestConnectionService
{
    public async Task<IReadOnlyList<InterestConnectionResponse>> ListAsync(InterestActor actor, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(actor, InterestPermissions.ConnectionView, cancellationToken);
        await safety.EnforceForMemberAsync(actor.MemberUserId, cancellationToken);
        return await views.MapAsync(await connections.ListForMemberAsync(actor.MemberUserId, cancellationToken), actor.MemberUserId, await people.MapAllAsync(cancellationToken), cancellationToken);
    }

    public async Task<InterestConnectionResponse> FindAsync(InterestActor actor, Guid connectionId, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(actor, InterestPermissions.ConnectionView, cancellationToken);
        return await MapAsync(await loader.RequireConnectionForMemberAsync(connectionId, actor.MemberUserId, cancellationToken), actor.MemberUserId, cancellationToken);
    }

    public async Task<InterestConnectionResponse> CloseAsync(InterestActor actor, Guid connectionId, InterestReasonRequest request, CancellationToken cancellationToken)
    {
        await access.EnsureDelegatedAsync(actor, InterestPermissions.ConnectionClose, DelegatedActions.AnswerInterests, cancellationToken);
        var connection = await loader.RequireConnectionForMemberAsync(connectionId, actor.MemberUserId, cancellationToken);
        var change = clock.Change(actor, request.Reason);
        connection.Close(change);
        await RecordClosureAsync(connection, change, cancellationToken);
        return await MapAsync(connection, actor.MemberUserId, cancellationToken);
    }

    private async Task RecordClosureAsync(InterestConnection connection, InterestChange change, CancellationToken cancellationToken)
    {
        events.WriteConnection(InterestEventTypes.InterestConnectionClosed, connection, change);
        audits.Write(new InterestAuditEntry(InterestAuditActions.ConnectionClosed, connection.EstablishedByInterestId, connection.Id), change);
        await committer.CommitAsync(cancellationToken);
    }

    private async Task<InterestConnectionResponse> MapAsync(InterestConnection connection, Guid viewerUserId, CancellationToken cancellationToken) =>
        await views.MapAsync(connection, viewerUserId, await people.MapOneAsync(connection.OtherMember(viewerUserId), cancellationToken), cancellationToken);
}
