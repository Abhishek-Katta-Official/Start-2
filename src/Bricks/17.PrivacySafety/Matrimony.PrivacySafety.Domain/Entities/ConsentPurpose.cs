using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class ConsentPurpose : AuditableEntity
{
    private ConsentPurpose()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public ConsentCategory Category { get; private set; }

    public bool IsRequired { get; private set; }

    public int CurrentTextVersion { get; private set; }

    public string AllowedChannels { get; private set; } = string.Empty;

    public int? ValidityDays { get; private set; }

    public DateTimeOffset EffectiveFrom { get; private set; }

    public DateTimeOffset? EffectiveTo { get; private set; }

    public int DisplayOrder { get; private set; }

    public IReadOnlyList<ConsentCaptureChannel> ListAllowedChannels() =>
        AllowedChannels.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(Enum.Parse<ConsentCaptureChannel>).ToList();

    public bool IsEffectiveOn(DateTimeOffset now) => EffectiveFrom <= now && (EffectiveTo is null || EffectiveTo > now);

    public int PublishNextTextVersion() => ++CurrentTextVersion;
}
