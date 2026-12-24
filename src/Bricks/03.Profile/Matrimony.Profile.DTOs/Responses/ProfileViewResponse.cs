namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileViewResponse(
    Guid ProfileId,
    Guid OwnerUserId,
    string ProfileNumber,
    string DisplayName,
    string Initials,
    int? Age,
    string Status,
    string? Headline,
    bool IsBirthTimeUncertain,
    IReadOnlyList<ProfileViewSectionResponse> Sections,
    IReadOnlyList<EducationResponse> Educations,
    IReadOnlyList<ProfileMediaResponse> Photos,
    string PhotoAccess,
    int HiddenPhotoCount,
    Guid? PhotoRequestId,
    IReadOnlyList<VerifiedAttributeResponse> VerifiedDetails);
