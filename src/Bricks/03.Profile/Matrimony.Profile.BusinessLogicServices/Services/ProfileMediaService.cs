using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileMediaService(IProfileMediaRepository media, ProfileLoader loader, ProfilePhotoWriter writer, ProfilePhotoModerator moderator, ProfileAccessResolver access, ProfileFileStore files, ProfileChangeCommitter committer, ProfileClock clock) : IProfileMediaService
{
    public async Task<IReadOnlyList<ProfileMediaResponse>> ListAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        (await writer.ListOwnedAsync(await loader.RequireAsync(memberUserId, cancellationToken), cancellationToken)).MapToResponses();

    public async Task<ProfileMediaResponse> UploadAsync(ProfileCommand command, ProfileUpload upload, CancellationToken cancellationToken)
    {
        var photo = await writer.AddAsync(await loader.FindOrCreateAsync(command, cancellationToken), upload, command.Actor, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return photo.MapToResponse();
    }

    public async Task<IReadOnlyList<ProfileMediaResponse>> SetPrimaryAsync(ProfileCommand command, Guid mediaId, CancellationToken cancellationToken)
    {
        var profile = await loader.RequireAsync(command.MemberUserId, cancellationToken);
        var photo = await writer.RequireOwnedAsync(profile, mediaId, cancellationToken);
        var photos = await writer.ListOwnedAsync(profile, cancellationToken);
        PhotoPrimaryRule.Apply(photos, photo.IsApproved || photo.ApprovalStatus == ApprovalStatus.Pending ? photo : null);
        await committer.CommitAsync(cancellationToken);
        return photos.MapToResponses();
    }

    public async Task<ProfileMediaResponse> ChangeVisibilityAsync(ProfileCommand command, Guid mediaId, MediaVisibilityRequest request, CancellationToken cancellationToken)
    {
        var photo = await writer.RequireOwnedAsync(await loader.RequireAsync(command.MemberUserId, cancellationToken), mediaId, cancellationToken);
        photo.ChangeVisibility(EnumReader.Read<MediaVisibility>(request.Visibility, "Visibility"));
        await committer.CommitAsync(cancellationToken);
        return photo.MapToResponse();
    }

    public async Task<IReadOnlyList<ProfileMediaResponse>> ReorderAsync(ProfileCommand command, ReorderPhotosRequest request, CancellationToken cancellationToken)
    {
        var photos = await writer.ListOwnedAsync(await loader.RequireAsync(command.MemberUserId, cancellationToken), cancellationToken);
        PhotoOrderRule.Apply(photos, request.MediaIds);
        await committer.CommitAsync(cancellationToken);
        return photos.MapToResponses();
    }

    public async Task<IReadOnlyList<ProfileMediaResponse>> DeleteAsync(ProfileCommand command, Guid mediaId, CancellationToken cancellationToken)
    {
        var photo = await writer.RequireOwnedAsync(await loader.RequireAsync(command.MemberUserId, cancellationToken), mediaId, cancellationToken);
        media.Remove(photo);
        await moderator.RefreshAfterRemovalAsync(photo, cancellationToken);
        await files.DeleteAsync(photo.StorageKey, cancellationToken);
        return await ListAsync(command.MemberUserId, cancellationToken);
    }

    public async Task<ProfileFileContent> OpenAsync(Guid mediaId, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var photo = await media.FindAsync(mediaId, cancellationToken) ?? throw ProfileErrors.MediaNotFound();
        await access.EnsureCanViewPhotoAsync(photo, await loader.RequireByIdAsync(photo.ProfileId, cancellationToken), viewerUserId, cancellationToken);
        return new ProfileFileContent(await files.OpenAsync(photo.StorageKey, cancellationToken), photo.ContentType, photo.FileName);
    }

    public async Task<IReadOnlyList<ProfileMediaResponse>> ListReviewQueueAsync(CancellationToken cancellationToken) =>
        (await media.ListPendingAsync(cancellationToken)).Select(photo => photo.MapToResponse()).ToList();

    public Task<ProfileMediaResponse> ApproveAsync(Guid mediaId, Guid reviewerUserId, CancellationToken cancellationToken) =>
        moderator.DecideAsync(mediaId, photo => photo.Approve(reviewerUserId, clock.Now), ProfileEventTypes.ProfilePhotoApproved, cancellationToken);

    public Task<ProfileMediaResponse> RejectAsync(Guid mediaId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken) =>
        moderator.DecideAsync(mediaId, photo => photo.Reject(reviewerUserId, ProfileReviewRules.RequireReason(request.Reason), clock.Now), ProfileEventTypes.ProfilePhotoRejected, cancellationToken);
}
