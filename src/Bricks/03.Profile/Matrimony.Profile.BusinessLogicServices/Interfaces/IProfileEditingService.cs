using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IProfileEditingService
{
    Task<MyProfileResponse?> FindAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<MyProfileResponse> CreateAsync(ProfileCommand command, CreateProfileRequest request, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveBasicAsync(ProfileCommand command, BasicSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SavePersonalAsync(ProfileCommand command, PersonalSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveFamilyAsync(ProfileCommand command, FamilySection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveCareerAsync(ProfileCommand command, CareerSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveLifestyleAsync(ProfileCommand command, LifestyleSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveHoroscopeAsync(ProfileCommand command, HoroscopeSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveContactAsync(ProfileCommand command, ContactSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> AddEducationAsync(ProfileCommand command, EducationSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> UpdateEducationAsync(ProfileCommand command, Guid educationId, EducationSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> RemoveEducationAsync(ProfileCommand command, Guid educationId, CancellationToken cancellationToken);
}
