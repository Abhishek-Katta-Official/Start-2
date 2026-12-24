using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class PhotoAccessRequestService(IPhotoAccessRequestRepository requests, ProfileLoader loader, PhotoRequestAuthority authority, PhotoRequestGate gate, PhotoRequestCreator creator, PhotoRequestFinder finder, PhotoRequestRecorder recorder, PhotoRequestBlockCloser blocks, PhotoRequestResponseBuilder responses, ProfileClock clock) : IPhotoAccessRequestService
{
    public const int MaximumListed = 100;

    public async Task<PhotoAccessRequestResponse> RequestAsync(PhotoRequestActor actor, Guid profileId, CancellationToken cancellationToken)
    {
        await authority.EnsureCanDecideAsync(actor, cancellationToken);
        var profile = await gate.RequireRequestableAsync(profileId, actor.MemberUserId, cancellationToken);
        return await responses.BuildAsync(await creator.FindOrCreateAsync(profile, actor, cancellationToken), PhotoRequestDirection.Outgoing, actor.MemberUserId, cancellationToken);
    }

    public Task<PhotoAccessRequestResponse> WithdrawAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken) =>
        DecideAsync(actor, requestId, PhotoRequestDirection.Outgoing, request => request.Withdraw(actor.ActorUserId, clock.Now), ProfileEventTypes.PhotoAccessWithdrawn, cancellationToken);

    public async Task<IReadOnlyList<PhotoAccessRequestResponse>> ListAsync(PhotoRequestActor actor, string? direction, string? status, CancellationToken cancellationToken)
    {
        await authority.EnsureCanActAsync(actor, cancellationToken);
        var side = EnumReader.ReadOptional<PhotoRequestDirection>(direction, "Direction") ?? PhotoRequestDirection.Incoming;
        var found = await requests.ListAsync(actor.MemberUserId, side, EnumReader.ReadOptional<PhotoAccessRequestStatus>(status, "Status"), MaximumListed, cancellationToken);
        return await responses.BuildAllAsync(found, side, actor.MemberUserId, cancellationToken);
    }

    public Task<PhotoAccessRequestResponse> ApproveAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken) =>
        DecideAsync(actor, requestId, PhotoRequestDirection.Incoming, request => request.Approve(actor.ActorUserId, clock.Now), ProfileEventTypes.PhotoAccessApproved, cancellationToken);

    public Task<PhotoAccessRequestResponse> DeclineAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken) =>
        DecideAsync(actor, requestId, PhotoRequestDirection.Incoming, request => request.Decline(actor.ActorUserId, clock.Now), ProfileEventTypes.PhotoAccessDeclined, cancellationToken);

    public Task<PhotoAccessRequestResponse> RevokeAsync(PhotoRequestActor actor, Guid requestId, CancellationToken cancellationToken) =>
        DecideAsync(actor, requestId, PhotoRequestDirection.Incoming, request => request.Revoke(actor.ActorUserId, clock.Now), ProfileEventTypes.PhotoAccessRevoked, cancellationToken);

    public Task<int> CloseBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken) =>
        blocks.CloseBetweenAsync(firstUserId, secondUserId, cancellationToken);

    private async Task<PhotoAccessRequestResponse> DecideAsync(PhotoRequestActor actor, Guid requestId, PhotoRequestDirection direction, Action<PhotoAccessRequest> change, string eventType, CancellationToken cancellationToken)
    {
        await authority.EnsureCanDecideAsync(actor, cancellationToken);
        var request = await finder.RequireAsync(actor.MemberUserId, requestId, direction, cancellationToken);
        change(request);
        await recorder.RecordAsync(request, await loader.RequireByIdAsync(request.ProfileId, cancellationToken), eventType, cancellationToken);
        return await responses.BuildAsync(request, direction, actor.MemberUserId, cancellationToken);
    }
}
