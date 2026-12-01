using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IStaffProfileService
{
    Task<MyProfileResponse?> FindAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveBasicAsync(Guid memberUserId, BasicSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SavePersonalAsync(Guid memberUserId, PersonalSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveFamilyAsync(Guid memberUserId, FamilySection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveCareerAsync(Guid memberUserId, CareerSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveLifestyleAsync(Guid memberUserId, LifestyleSection section, CancellationToken cancellationToken);

    Task<MyProfileResponse> SaveContactAsync(Guid memberUserId, ContactSection section, CancellationToken cancellationToken);
}
