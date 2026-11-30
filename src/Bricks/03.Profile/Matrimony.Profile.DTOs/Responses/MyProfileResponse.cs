using Matrimony.Profile.DTOs.Sections;

namespace Matrimony.Profile.DTOs.Responses;

public sealed record MyProfileResponse(
    Guid Id,
    string Status,
    int CompletionPercent,
    IReadOnlyList<string> CompletedSections,
    IReadOnlyList<string> MissingFields,
    string? RejectionReason,
    DateTimeOffset? SubmittedOn,
    DateTimeOffset? ReviewedOn,
    BasicSection Basic,
    PersonalSection Personal,
    FamilySection Family,
    CareerSection Career,
    LifestyleSection Lifestyle,
    ContactSection Contact);
