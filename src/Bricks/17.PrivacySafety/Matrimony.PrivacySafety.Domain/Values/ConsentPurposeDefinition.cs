using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record ConsentPurposeDefinition(
    string Code,
    string Name,
    string Description,
    ConsentCategory Category,
    bool IsRequired,
    IReadOnlyList<ConsentCaptureChannel> AllowedChannels,
    int? ValidityDays,
    int DisplayOrder);
