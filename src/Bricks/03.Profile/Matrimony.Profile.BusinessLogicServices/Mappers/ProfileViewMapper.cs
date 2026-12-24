using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileViewMapper
{
    public static ProfileViewResponse MapToView(this MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields, ProfilePhotoExposure photos, IReadOnlyList<VerifiedAttribute> verified, DateOnly today, bool includesPrivateFields) =>
        new(
            profile.Id,
            profile.OwnerUserId,
            profile.ProfileNumber,
            profile.Basic.DisplayName ?? profile.Basic.FormatDisplayName(),
            profile.Basic.FormatInitials(),
            profile.CalculateAge(today),
            profile.Status.ToString(),
            profile.Personal.Headline,
            profile.Horoscope.IsBirthTimeUncertain,
            ListSections(profile, fields, includesPrivateFields),
            IsShown(fields, "education.records", includesPrivateFields) ? profile.Educations.MapToResponses() : [],
            photos.Photos.MapToResponses(),
            photos.Access.ToString(),
            photos.HiddenPhotoCount,
            photos.PhotoRequestId,
            verified.MapToResponses());

    private static IReadOnlyList<ProfileViewSectionResponse> ListSections(MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields, bool includesPrivateFields) =>
        fields
            .Where(field => field.Visible && (includesPrivateFields || field.PubliclyVisible) && field.Definition.Kind != ProfileFieldKind.Records)
            .Select(field => (Field: field, Value: ProfileFieldFormatter.Format(field.Definition.Read(profile))))
            .Where(item => item.Value is not null)
            .GroupBy(item => item.Field.Section)
            .OrderBy(group => group.Key)
            .Select(group => new ProfileViewSectionResponse(group.Key.ToString(), group.Select(item => new ProfileViewFieldResponse(item.Field.Code, item.Field.Label, item.Value!)).ToList()))
            .ToList();

    private static bool IsShown(IReadOnlyList<EffectiveProfileField> fields, string code, bool includesPrivateFields) =>
        fields.Any(field => field.Code == code && field.Visible && (includesPrivateFields || field.PubliclyVisible));
}
