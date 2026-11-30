using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IMemberProfileService
{
    Task<MyProfileResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveBasicAsync(Guid userId, BasicSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SavePersonalAsync(Guid userId, PersonalSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveFamilyAsync(Guid userId, FamilySection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveCareerAsync(Guid userId, CareerSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveLifestyleAsync(Guid userId, LifestyleSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveContactAsync(Guid userId, ContactSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SubmitAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileCardResponse>> ListReviewQueueAsync(CancellationToken cancellationToken);

    Task<ProfileCardResponse> ApproveAsync(Guid profileId, Guid reviewerUserId, CancellationToken cancellationToken);

    Task<ProfileCardResponse> RejectAsync(Guid profileId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken);

    Task<ProfileSearchResponse> SearchAsync(Guid userId, ProfileSearchRequest request, CancellationToken cancellationToken);

    Task<ProfileSearchResponse> SearchAsStaffAsync(ProfileSearchRequest request, CancellationToken cancellationToken);

    Task<ProfileCardResponse?> FindCardAsync(Guid id, bool includeUnpublished, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileCardResponse>> ListAsync(CancellationToken cancellationToken);

    Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
