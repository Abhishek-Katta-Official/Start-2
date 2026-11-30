using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Queries;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.Profile.Models.ValueObjects;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class MemberProfileService(
    IMemberProfileRepository repository,
    IFeatureGate featureGate,
    TimeProvider timeProvider) : IMemberProfileService
{
    private const int SearchLimit = 500;

    private DateOnly Today => DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

    public async Task<MyProfileResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await repository.FindByOwnerAsync(userId, cancellationToken);
        return profile?.MapToMine();
    }

    public Task<MyProfileResponse> SaveBasicAsync(Guid userId, BasicSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile =>
        {
            if (section.DateOfBirth is { } birthDate && birthDate > Today)
            {
                throw new BusinessRuleException("profile.invalid_birth_date", "Date of birth cannot be in the future.");
            }

            profile.UpdateBasic(
                section.FirstName,
                section.LastName,
                EnumReader.ReadOptional<Gender>(section.Gender, "Gender"),
                section.DateOfBirth,
                EnumReader.ReadOptional<MaritalStatus>(section.MaritalStatus, "Marital status"));
        }, cancellationToken);

    public Task<MyProfileResponse> SavePersonalAsync(Guid userId, PersonalSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdatePersonal(section.HeightCm, section.MotherTongue, section.Country, section.State, section.City), cancellationToken);

    public Task<MyProfileResponse> SaveFamilyAsync(Guid userId, FamilySection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateFamily(section.FatherName, section.FatherOccupation, section.MotherName, section.MotherOccupation, section.SiblingCount, section.FamilyType, section.FamilyValues), cancellationToken);

    public Task<MyProfileResponse> SaveCareerAsync(Guid userId, CareerSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateCareer(section.HighestEducation, section.EducationField, section.Occupation, section.Employer, section.AnnualIncomeRange), cancellationToken);

    public Task<MyProfileResponse> SaveLifestyleAsync(Guid userId, LifestyleSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateLifestyle(section.Religion, section.Community, section.Caste, section.Diet, section.Smoking, section.Drinking, section.AboutMe), cancellationToken);

    public Task<MyProfileResponse> SaveContactAsync(Guid userId, ContactSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(userId, profile => profile.UpdateContact(section.ContactEmail, section.AlternatePhone, section.IncomeVisibility), cancellationToken);

    public async Task<MyProfileResponse> SubmitAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await repository.FindByOwnerAsync(userId, cancellationToken)
            ?? throw new BusinessRuleException("profile.not_found", "Fill in your profile before submitting.");
        profile.Submit(timeProvider.GetUtcNow());
        await repository.SaveChangesAsync(cancellationToken);
        return profile.MapToMine();
    }

    public async Task<IReadOnlyList<ProfileCardResponse>> ListReviewQueueAsync(CancellationToken cancellationToken)
    {
        var profiles = await repository.ListByStatusAsync(MemberProfileStatus.Submitted, cancellationToken);
        return profiles.Select(profile => profile.MapToCard(Today)).ToList();
    }

    public async Task<ProfileCardResponse> ApproveAsync(Guid profileId, Guid reviewerUserId, CancellationToken cancellationToken)
    {
        var profile = await RequireAsync(profileId, cancellationToken);
        profile.Approve(reviewerUserId, timeProvider.GetUtcNow());
        await repository.SaveChangesAsync(cancellationToken);
        return profile.MapToCard(Today);
    }

    public async Task<ProfileCardResponse> RejectAsync(Guid profileId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await RequireAsync(profileId, cancellationToken);
        profile.Reject(reviewerUserId, request.Reason, timeProvider.GetUtcNow());
        await repository.SaveChangesAsync(cancellationToken);
        return profile.MapToCard(Today);
    }

    public async Task<ProfileSearchResponse> SearchAsync(Guid userId, ProfileSearchRequest request, CancellationToken cancellationToken)
    {
        var own = await repository.FindByOwnerAsync(userId, cancellationToken);
        if (own?.Status != MemberProfileStatus.Published)
        {
            throw new BusinessRuleException("search.profile_not_published", "Your profile must be verified and published before you can search.");
        }

        if (UsesAdvancedFilters(request) && !await featureGate.IsEnabledAsync(userId, FeatureCodes.AdvancedSearch, cancellationToken))
        {
            throw new BusinessRuleException("search.upgrade_required", "Height, education and mother tongue filters need the Basic plan or higher.");
        }

        return await RunSearchAsync(request, [MemberProfileStatus.Published], userId, cancellationToken);
    }

    public Task<ProfileSearchResponse> SearchAsStaffAsync(ProfileSearchRequest request, CancellationToken cancellationToken) =>
        RunSearchAsync(request, Enum.GetValues<MemberProfileStatus>(), null, cancellationToken);

    public async Task<ProfileCardResponse?> FindCardAsync(Guid id, bool includeUnpublished, CancellationToken cancellationToken)
    {
        var profile = await repository.FindAsync(id, cancellationToken);
        return profile is null || (!includeUnpublished && profile.Status != MemberProfileStatus.Published)
            ? null
            : profile.MapToCard(Today);
    }

    public async Task<IReadOnlyList<ProfileCardResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var profiles = await repository.ListAsync(cancellationToken);
        return profiles.Select(profile => profile.MapToCard(Today)).ToList();
    }

    public async Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var profiles = await repository.ListAsync(cancellationToken);
        var statistics = new MemberProfileStatistics(
            profiles.Count,
            profiles.Count(profile => profile.Status == MemberProfileStatus.Published),
            profiles.Count(profile => profile.Status == MemberProfileStatus.Suspended));
        return statistics.MapToResponse();
    }

    private async Task<MyProfileResponse> SaveSectionAsync(Guid userId, Action<MemberProfile> update, CancellationToken cancellationToken)
    {
        var profile = await repository.FindByOwnerAsync(userId, cancellationToken);
        if (profile is null)
        {
            profile = MemberProfile.Create(userId);
            repository.Add(profile);
        }

        update(profile);
        await repository.SaveChangesAsync(cancellationToken);
        return profile.MapToMine();
    }

    private async Task<MemberProfile> RequireAsync(Guid profileId, CancellationToken cancellationToken) =>
        await repository.FindAsync(profileId, cancellationToken)
        ?? throw new BusinessRuleException("profile.not_found", "Profile not found.");

    private async Task<ProfileSearchResponse> RunSearchAsync(
        ProfileSearchRequest request,
        IReadOnlyList<MemberProfileStatus> statuses,
        Guid? excludedOwnerUserId,
        CancellationToken cancellationToken)
    {
        var today = Today;
        var criteria = new ProfileSearchCriteria(
            statuses,
            excludedOwnerUserId,
            EnumReader.ReadOptional<Gender>(request.Gender, "Gender"),
            request.MaxAge is { } maxAge ? today.AddYears(-(maxAge + 1)).AddDays(1) : null,
            request.MinAge is { } minAge ? today.AddYears(-minAge) : null,
            request.MinHeightCm,
            request.MaxHeightCm,
            Normalize(request.Religions),
            Normalize(request.MotherTongues),
            Normalize(request.Cities),
            Normalize(request.Educations),
            Normalize(request.MaritalStatuses).Select(value => EnumReader.Read<MaritalStatus>(value, "Marital status")).ToList(),
            SearchLimit);

        var profiles = await repository.SearchAsync(criteria, cancellationToken);
        var ranked = profiles
            .Select(profile => (Profile: profile, Evaluation: ProfileMatchScorer.Evaluate(profile, request)))
            .OrderByDescending(item => item.Evaluation.Score ?? 0)
            .ThenByDescending(item => item.Profile.ReviewedOn ?? item.Profile.CreatedOn)
            .ToList();

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);
        var items = ranked
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(item => item.Profile.MapToCard(today, item.Evaluation))
            .ToList();

        return new ProfileSearchResponse(items, ranked.Count, page, pageSize);
    }

    private static bool UsesAdvancedFilters(ProfileSearchRequest request) =>
        request.MinHeightCm.HasValue
        || request.MaxHeightCm.HasValue
        || request.Educations is { Count: > 0 }
        || request.MotherTongues is { Count: > 0 };

    private static IReadOnlyList<string> Normalize(IReadOnlyList<string>? values) =>
        values?.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? [];
}
