using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class MemberProfileService(
    IMemberProfileRepository repository,
    ProfileSearchAccessGuard searchGuard,
    TimeProvider timeProvider) : IMemberProfileService
{
    private DateOnly Today => timeProvider.GetUtcNow().ToDateOnly();

    public async Task<MyProfileResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.FindByOwnerAsync(userId, cancellationToken))?.MapToMine();

    public Task<MyProfileResponse> SaveBasicAsync(Guid userId, BasicSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateBasic(section.MapToDomain()), cancellationToken);

    public Task<MyProfileResponse> SavePersonalAsync(Guid userId, PersonalSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdatePersonal(section.MapToDomain()), cancellationToken);

    public Task<MyProfileResponse> SaveFamilyAsync(Guid userId, FamilySection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateFamily(section.MapToDomain()), cancellationToken);

    public Task<MyProfileResponse> SaveCareerAsync(Guid userId, CareerSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateCareer(section.MapToDomain()), cancellationToken);

    public Task<MyProfileResponse> SaveLifestyleAsync(Guid userId, LifestyleSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateLifestyle(section.MapToDomain()), cancellationToken);

    public Task<MyProfileResponse> SaveContactAsync(Guid userId, ContactSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateContact(section.MapToDomain()), cancellationToken);

    public async Task<MyProfileResponse> SubmitAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await repository.RequireByOwnerAsync(userId, cancellationToken);
        profile.Submit(timeProvider.GetUtcNow());
        return (await repository.SaveAsync(profile, cancellationToken)).MapToMine();
    }

    public async Task<IReadOnlyList<ProfileCardResponse>> ListReviewQueueAsync(CancellationToken cancellationToken) =>
        (await repository.ListByStatusAsync(MemberProfileStatus.Submitted, cancellationToken)).MapToCards(Today);

    public Task<ProfileCardResponse> ApproveAsync(Guid profileId, Guid reviewerUserId, CancellationToken cancellationToken) =>
        ReviewAsync(profileId, profile => profile.Approve(reviewerUserId, timeProvider.GetUtcNow()), cancellationToken);

    public Task<ProfileCardResponse> RejectAsync(Guid profileId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken) =>
        ReviewAsync(profileId, profile => profile.Reject(reviewerUserId, request.Reason, timeProvider.GetUtcNow()), cancellationToken);

    public async Task<ProfileSearchResponse> SearchAsync(Guid userId, ProfileSearchRequest request, CancellationToken cancellationToken)
    {
        await searchGuard.EnsureCanSearchAsync(userId, request, cancellationToken);
        return await RunSearchAsync(request, [MemberProfileStatus.Published], userId, cancellationToken);
    }

    public Task<ProfileSearchResponse> SearchAsStaffAsync(ProfileSearchRequest request, CancellationToken cancellationToken) =>
        RunSearchAsync(request, Enum.GetValues<MemberProfileStatus>(), null, cancellationToken);

    public async Task<ProfileCardResponse?> FindCardAsync(Guid id, bool includeUnpublished, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken) is { } profile && (includeUnpublished || profile.Status == MemberProfileStatus.Published)
            ? profile.MapToCard(Today)
            : null;

    public async Task<IReadOnlyList<ProfileCardResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToCards(Today);

    public async Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToStatistics().MapToResponse();

    private async Task<MyProfileResponse> SaveSectionAsync(Guid userId, Action<MemberProfile> update, CancellationToken cancellationToken)
    {
        var profile = await repository.FindOrCreateAsync(userId, cancellationToken);
        update(profile);
        return (await repository.SaveAsync(profile, cancellationToken)).MapToMine();
    }

    private async Task<ProfileCardResponse> ReviewAsync(Guid profileId, Action<MemberProfile> review, CancellationToken cancellationToken)
    {
        var profile = await repository.RequireAsync(profileId, cancellationToken);
        review(profile);
        return (await repository.SaveAsync(profile, cancellationToken)).MapToCard(Today);
    }

    private async Task<ProfileSearchResponse> RunSearchAsync(ProfileSearchRequest request, IReadOnlyList<MemberProfileStatus> statuses, Guid? excludedOwnerUserId, CancellationToken cancellationToken)
    {
        var criteria = ProfileSearchCriteriaFactory.Create(request, statuses, excludedOwnerUserId, Today);
        var ranked = (await repository.SearchAsync(criteria, cancellationToken)).Rank(request);
        return ranked.MapToSearchResponse(request.ReadPage(), request.ReadPageSize(), Today);
    }
}
