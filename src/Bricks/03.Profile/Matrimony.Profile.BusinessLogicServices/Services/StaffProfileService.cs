using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class StaffProfileService(IMemberProfileRepository repository) : IStaffProfileService
{
    private const ProfileEditor Staff = ProfileEditor.Staff;

    public async Task<MyProfileResponse?> FindAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        (await repository.FindByOwnerAsync(memberUserId, cancellationToken))?.MapToMine();

    public Task<MyProfileResponse> SaveBasicAsync(Guid memberUserId, BasicSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(memberUserId, profile => profile.UpdateBasic(section.MapToDomain(), Staff), cancellationToken);

    public Task<MyProfileResponse> SavePersonalAsync(Guid memberUserId, PersonalSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(memberUserId, profile => profile.UpdatePersonal(section.MapToDomain(), Staff), cancellationToken);

    public Task<MyProfileResponse> SaveFamilyAsync(Guid memberUserId, FamilySection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(memberUserId, profile => profile.UpdateFamily(section.MapToDomain(), Staff), cancellationToken);

    public Task<MyProfileResponse> SaveCareerAsync(Guid memberUserId, CareerSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(memberUserId, profile => profile.UpdateCareer(section.MapToDomain(), Staff), cancellationToken);

    public Task<MyProfileResponse> SaveLifestyleAsync(Guid memberUserId, LifestyleSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(memberUserId, profile => profile.UpdateLifestyle(section.MapToDomain(), Staff), cancellationToken);

    public Task<MyProfileResponse> SaveContactAsync(Guid memberUserId, ContactSection section, CancellationToken cancellationToken) =>
        SaveSectionAsync(memberUserId, profile => profile.UpdateContact(section.MapToDomain(), Staff), cancellationToken);

    private async Task<MyProfileResponse> SaveSectionAsync(Guid memberUserId, Action<MemberProfile> update, CancellationToken cancellationToken)
    {
        var profile = await repository.FindOrCreateAsync(memberUserId, cancellationToken);
        update(profile);
        return (await repository.SaveAsync(profile, cancellationToken)).MapToMine();
    }
}
