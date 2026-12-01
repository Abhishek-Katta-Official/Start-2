using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestService(
    IInterestRequestRepository interests,
    IEngagementSettingsRepository settings,
    InterestSendGuard guard,
    InterestChangeRecorder recorder,
    InterestInboxReader inbox,
    InterestExpirer expirer,
    TimeProvider timeProvider) : IInterestService
{
    public async Task<InterestInboxResponse> ListInboxAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        await expirer.ExpireDueAsync(cancellationToken);
        return await inbox.ReadAsync(memberUserId, cancellationToken);
    }

    public async Task<InterestInboxResponse> SendAsync(Guid memberUserId, Guid actorUserId, SendInterestRequest request, CancellationToken cancellationToken)
    {
        var current = await settings.ReadCurrentAsync(cancellationToken);
        var now = timeProvider.GetUtcNow();
        await guard.EnsureCanSendAsync(memberUserId, request.ReceiverUserId, current, now, cancellationToken);
        var interest = interests.Add(InterestRequest.Send(memberUserId, request.ReceiverUserId, request.Message, actorUserId, now, current.InterestExpiryDays));
        await recorder.SaveAsync(interest, cancellationToken);
        return await inbox.ReadAsync(memberUserId, cancellationToken);
    }

    public Task<InterestInboxResponse> AcceptAsync(Guid memberUserId, Guid actorUserId, Guid interestId, CancellationToken cancellationToken) =>
        ChangeAsync(memberUserId, interestId, interest => interest.Accept(memberUserId, actorUserId, timeProvider.GetUtcNow()), cancellationToken);

    public Task<InterestInboxResponse> DeclineAsync(Guid memberUserId, Guid actorUserId, Guid interestId, CancellationToken cancellationToken) =>
        ChangeAsync(memberUserId, interestId, interest => interest.Decline(memberUserId, actorUserId, timeProvider.GetUtcNow()), cancellationToken);

    public Task<InterestInboxResponse> WithdrawAsync(Guid memberUserId, Guid actorUserId, Guid interestId, CancellationToken cancellationToken) =>
        ChangeAsync(memberUserId, interestId, interest => interest.Withdraw(memberUserId, actorUserId, timeProvider.GetUtcNow()), cancellationToken);

    public Task<int> ExpireDueAsync(CancellationToken cancellationToken) => expirer.ExpireDueAsync(cancellationToken);

    public async Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await interests.ListAsync(cancellationToken)).MapToStatisticsResponse();

    private async Task<InterestInboxResponse> ChangeAsync(Guid memberUserId, Guid interestId, Action<InterestRequest> change, CancellationToken cancellationToken)
    {
        var interest = await interests.RequireAsync(interestId, cancellationToken);
        change(interest);
        await recorder.SaveAsync(interest, cancellationToken);
        return await inbox.ReadAsync(memberUserId, cancellationToken);
    }
}
