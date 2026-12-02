using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileLifecycleService(IMemberProfileRepository profiles, ProfileLifecycleRunner runner, ProfileClock clock) : IProfileLifecycleService
{
    public Task<MyProfileResponse> SubmitAsync(ProfileCommand command, CancellationToken cancellationToken) =>
        runner.RunAsync(command.MemberUserId, (profile, context) => profile.Submit(context.MissingFields, context.Now), ProfileEventTypes.ProfileSubmittedForReview, cancellationToken);

    public Task<MyProfileResponse> PublishAsync(ProfileCommand command, CancellationToken cancellationToken) =>
        runner.RunAsync(command.MemberUserId, (profile, context) => profile.Publish(context.MissingFields, context.Now), ProfileEventTypes.ProfilePublished, cancellationToken);

    public Task<MyProfileResponse> UnpublishAsync(ProfileCommand command, UnpublishProfileRequest request, CancellationToken cancellationToken) =>
        runner.RunAsync(command.MemberUserId, (profile, context) => profile.Unpublish(request.Reason, context.Now), ProfileEventTypes.ProfileUnpublished, cancellationToken);

    public Task<MyProfileResponse> ArchiveAsync(ProfileCommand command, CancellationToken cancellationToken) =>
        runner.RunAsync(command.MemberUserId, (profile, context) => profile.Archive(context.Now), ProfileEventTypes.ProfileArchived, cancellationToken);

    public Task<MyProfileResponse> RestoreAsync(ProfileCommand command, CancellationToken cancellationToken) =>
        runner.RunAsync(command.MemberUserId, (profile, _) => profile.Restore(), ProfileEventTypes.ProfileRestored, cancellationToken);

    public async Task<IReadOnlyList<ProfileCardResponse>> ListReviewQueueAsync(CancellationToken cancellationToken) =>
        (await profiles.ListByStatusAsync(MemberProfileStatus.Submitted, cancellationToken)).MapToCards(clock.Today);

    public async Task<ProfileCardResponse> ApproveAsync(Guid profileId, Guid reviewerUserId, CancellationToken cancellationToken) =>
        (await runner.RunByIdAsync(profileId, (profile, context) => profile.Approve(reviewerUserId, context.Now), ProfileEventTypes.ProfileApproved, cancellationToken)).MapToCard(clock.Today);

    public async Task<ProfileCardResponse> RejectAsync(Guid profileId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken) =>
        (await runner.RunByIdAsync(profileId, (profile, context) => profile.Reject(reviewerUserId, request.Reason, context.Now), ProfileEventTypes.ProfileRejected, cancellationToken)).MapToCard(clock.Today);
}
