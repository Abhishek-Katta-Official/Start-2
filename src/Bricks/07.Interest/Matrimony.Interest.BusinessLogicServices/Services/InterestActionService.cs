using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestActionService(
    InterestAccessGuard access,
    InterestSender sender,
    InterestActionRunner runner,
    InterestConnector connector,
    InterestSafetyGate safety,
    InterestResponseBuilder responses) : IInterestActionService
{
    public async Task<InterestDetailResponse> SendAsync(InterestActor actor, SendInterestRequest request, CancellationToken cancellationToken)
    {
        await access.EnsureDelegatedAsync(actor, InterestPermissions.MatchmakerSend, DelegatedActions.SendInterests, cancellationToken);
        var interest = await sender.FindExistingAsync(actor.MemberUserId, request, cancellationToken) ?? await sender.SendAsync(actor, request, cancellationToken);
        return await responses.BuildDetailAsync(interest, actor.MemberUserId, cancellationToken);
    }

    public Task<InterestDetailResponse> AcceptAsync(InterestActor actor, Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken) =>
        runner.RunAsync(actor, interestId, new(InterestActionCodes.Accept, InterestPermissions.MatchmakerManage, InterestEventTypes.InterestAccepted, async (context, token) =>
        {
            await safety.EnsureCounterpartActiveAsync(context.Interest, actor.MemberUserId, token);
            context.Interest.Accept(context.Change, request.MapToReplyInput(), context.Settings.MaximumMessageLength);
            await connector.EstablishAsync(context.Interest, context.Change, token);
        }), cancellationToken);

    public Task<InterestDetailResponse> DeclineAsync(InterestActor actor, Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken) =>
        runner.RunAsync(actor, interestId, InterestActionPlan.Of(InterestActionCodes.Decline, InterestPermissions.MatchmakerManage, InterestEventTypes.InterestDeclined,
            context => context.Interest.Decline(context.Change, request.MapToReplyInput(), context.Settings.MaximumMessageLength)), cancellationToken);

    public Task<InterestDetailResponse> WithdrawAsync(InterestActor actor, Guid interestId, InterestActionRequest? request, CancellationToken cancellationToken) =>
        runner.RunAsync(actor, interestId, InterestActionPlan.Of(InterestActionCodes.Withdraw, InterestPermissions.MatchmakerManage, InterestEventTypes.InterestWithdrawn,
            context => context.Interest.Withdraw(context.Change.Because(request?.Message))), cancellationToken);

    public Task<InterestDetailResponse> RequestInformationAsync(InterestActor actor, Guid interestId, InterestActionRequest request, CancellationToken cancellationToken) =>
        runner.RunAsync(actor, interestId, InterestActionPlan.Of(InterestActionCodes.RequestInformation, InterestPermissions.MatchmakerManage, InterestEventTypes.InterestInformationRequested,
            context => context.Interest.RequestInformation(context.Change, request.MapToReplyInput(), context.Settings)), cancellationToken);

    public Task<InterestDetailResponse> RespondInformationAsync(InterestActor actor, Guid interestId, InterestActionRequest request, CancellationToken cancellationToken) =>
        runner.RunAsync(actor, interestId, InterestActionPlan.Of(InterestActionCodes.RespondInformation, InterestPermissions.MatchmakerManage, InterestEventTypes.InterestInformationResponded,
            context => context.Interest.RespondInformation(context.Change, request.Message, context.Settings.MaximumMessageLength)), cancellationToken);

    public Task<InterestDetailResponse> RemindAsync(InterestActor actor, Guid interestId, CancellationToken cancellationToken) =>
        runner.RunAsync(actor, interestId, InterestActionPlan.Of(InterestActionCodes.Remind, InterestPermissions.MatchmakerManage, InterestEventTypes.InterestReminderDue,
            context => context.Interest.Remind(context.Change, context.Settings)), cancellationToken);
}
