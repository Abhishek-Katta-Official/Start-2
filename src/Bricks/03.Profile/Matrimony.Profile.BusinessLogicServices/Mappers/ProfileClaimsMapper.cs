using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileClaimsMapper
{
    public static ProfileClaims MapToClaims(this MemberProfile profile) =>
        new(
            profile.OwnerUserId,
            profile.Basic.DisplayName ?? profile.Basic.FormatDisplayName(),
            profile.Basic.DateOfBirth,
            profile.Career.HighestEducation,
            profile.Career.EducationField,
            profile.Career.Occupation,
            profile.Career.EmploymentType);
}
