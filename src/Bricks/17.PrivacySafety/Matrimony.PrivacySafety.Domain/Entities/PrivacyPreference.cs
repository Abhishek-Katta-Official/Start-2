using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class PrivacyPreference : AuditableEntity
{
    public const AudienceVisibility DefaultLastSeenVisibility = AudienceVisibility.Connections;

    private PrivacyPreference()
    {
    }

    public Guid SubjectUserId { get; private set; }

    public ProfileDiscoverability ProfileDiscoverability { get; private set; }

    public AudienceVisibility PhotoVisibility { get; private set; }

    public AudienceVisibility ContactVisibility { get; private set; }

    public AudienceVisibility OnlineStatusVisibility { get; private set; }

    public AudienceVisibility LastSeenVisibility { get; private set; }

    public int Version { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public static PrivacyPreference CreateDefault(Guid subjectUserId, DateTimeOffset now) =>
        new()
        {
            SubjectUserId = subjectUserId,
            ProfileDiscoverability = ProfileDiscoverability.PublicToEligible,
            PhotoVisibility = AudienceVisibility.Members,
            ContactVisibility = AudienceVisibility.Connections,
            OnlineStatusVisibility = AudienceVisibility.Members,
            LastSeenVisibility = DefaultLastSeenVisibility,
            UpdatedAt = now,
        };

    public void Apply(PrivacySettings settings, DateTimeOffset now)
    {
        (ProfileDiscoverability, PhotoVisibility, ContactVisibility) = (settings.ProfileDiscoverability, settings.PhotoVisibility, settings.ContactVisibility);
        (OnlineStatusVisibility, LastSeenVisibility) = (settings.OnlineStatusVisibility, settings.LastSeenVisibility);
        (Version, UpdatedAt) = (Version + 1, now);
    }
}
