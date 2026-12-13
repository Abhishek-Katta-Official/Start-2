using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoRequestCreator(IPhotoAccessRequestRepository requests, IProfileUnitOfWork unitOfWork, PhotoRequestGate gate, PhotoRequestRecorder recorder, ProfileClock clock)
{
    public async Task<PhotoAccessRequest> FindOrCreateAsync(MemberProfile profile, PhotoRequestActor actor, CancellationToken cancellationToken)
    {
        var latest = await requests.FindLatestAsync(profile.OwnerUserId, actor.MemberUserId, cancellationToken);
        if (latest is { IsOpen: true }) return latest;
        await gate.EnsureAllowedAsync(actor.MemberUserId, latest, cancellationToken);
        return await CreateOrFindConcurrentAsync(profile, actor, cancellationToken);
    }

    private async Task<PhotoAccessRequest> CreateOrFindConcurrentAsync(MemberProfile profile, PhotoRequestActor actor, CancellationToken cancellationToken)
    {
        try
        {
            return await recorder.RecordAsync(requests.Add(PhotoAccessRequest.Create(profile, actor.MemberUserId, actor.ActorUserId, clock.Now)), profile, ProfileEventTypes.PhotoAccessRequested, cancellationToken);
        }
        catch (BusinessRuleException exception) when (ProfileErrors.IsConflict(exception))
        {
            unitOfWork.DiscardChanges();
            return await RequireConcurrentOpenAsync(profile, actor, cancellationToken);
        }
    }

    private async Task<PhotoAccessRequest> RequireConcurrentOpenAsync(MemberProfile profile, PhotoRequestActor actor, CancellationToken cancellationToken) =>
        await requests.FindLatestAsync(profile.OwnerUserId, actor.MemberUserId, cancellationToken) is { IsOpen: true } concurrent ? concurrent : throw ProfileErrors.Conflict();
}
