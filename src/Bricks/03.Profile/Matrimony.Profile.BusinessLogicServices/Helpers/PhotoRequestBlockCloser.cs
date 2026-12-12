using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoRequestBlockCloser(IPhotoAccessRequestRepository requests, IMemberProfileRepository profiles, PhotoRequestRecorder recorder, ProfileChangeCommitter committer, ProfileClock clock)
{
    public async Task<int> CloseBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken)
    {
        var closed = (await requests.ListOpenBetweenAsync(firstUserId, secondUserId, cancellationToken)).Where(request => request.CloseForBlock(clock.Now)).ToList();
        foreach (var request in closed)
        {
            await WriteAsync(request, cancellationToken);
        }
        await committer.CommitAsync(cancellationToken);
        return closed.Count;
    }

    private async Task WriteAsync(PhotoAccessRequest request, CancellationToken cancellationToken)
    {
        if (await profiles.FindAsync(request.ProfileId, cancellationToken) is { } profile) recorder.Write(request, profile, ProfileEventTypes.PhotoAccessRevoked);
    }
}
