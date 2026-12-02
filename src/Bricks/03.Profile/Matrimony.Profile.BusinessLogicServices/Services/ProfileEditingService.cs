using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileEditingService(IMemberProfileRepository profiles, ProfileSectionEditor editor, ProfileRegistrar registrar, ProfileResponseBuilder responses) : IProfileEditingService
{
    public async Task<MyProfileResponse?> FindAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await profiles.FindByOwnerAsync(memberUserId, cancellationToken) is { } profile ? await responses.BuildMineAsync(profile, cancellationToken) : null;

    public Task<MyProfileResponse> CreateAsync(ProfileCommand command, CreateProfileRequest request, CancellationToken cancellationToken) =>
        registrar.RegisterAsync(command, request, cancellationToken);

    public Task<MyProfileResponse> SaveBasicAsync(ProfileCommand command, BasicSection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Basic, (profile, change) => profile.UpdateBasic(section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> SavePersonalAsync(ProfileCommand command, PersonalSection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Personal, (profile, change) => profile.UpdatePersonal(section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> SaveFamilyAsync(ProfileCommand command, FamilySection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Family, (profile, change) => profile.UpdateFamily(section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> SaveCareerAsync(ProfileCommand command, CareerSection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Career, (profile, change) => profile.UpdateCareer(section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> SaveLifestyleAsync(ProfileCommand command, LifestyleSection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Lifestyle, (profile, change) => profile.UpdateLifestyle(section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> SaveHoroscopeAsync(ProfileCommand command, HoroscopeSection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Horoscope, (profile, change) => profile.UpdateHoroscope(section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> SaveContactAsync(ProfileCommand command, ContactSection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Contact, (profile, change) => profile.UpdateContact(section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> AddEducationAsync(ProfileCommand command, EducationSection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Education, (profile, change) => profile.AddEducation(section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> UpdateEducationAsync(ProfileCommand command, Guid educationId, EducationSection section, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Education, (profile, change) => profile.UpdateEducation(educationId, section.MapToDomain(), change), cancellationToken);

    public Task<MyProfileResponse> RemoveEducationAsync(ProfileCommand command, Guid educationId, CancellationToken cancellationToken) =>
        editor.EditAsync(command, ProfileSection.Education, (profile, change) => profile.RemoveEducation(educationId, change), cancellationToken);
}
