namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileViewSectionResponse(string Section, IReadOnlyList<ProfileViewFieldResponse> Fields);
