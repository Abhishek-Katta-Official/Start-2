using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class PhotoRequestRecorder(ProfileEventWriter events, ProfileChangeCommitter committer)
{
    public void Write(PhotoAccessRequest request, MemberProfile profile, string eventType) =>
        events.Write(eventType, profile, new { RequestId = request.Id, request.RequesterUserId, Status = request.Status.ToString() });

    public async Task<PhotoAccessRequest> RecordAsync(PhotoAccessRequest request, MemberProfile profile, string eventType, CancellationToken cancellationToken)
    {
        Write(request, profile, eventType);
        await committer.CommitAsync(cancellationToken);
        return request;
    }
}
