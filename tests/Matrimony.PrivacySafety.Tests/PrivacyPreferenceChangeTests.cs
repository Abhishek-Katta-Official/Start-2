using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.Tests.Fakes;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Safety;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class PrivacyPreferenceChangeTests
{
    private static UpdatePrivacyPreferencesRequest Hidden(int expectedVersion = 0) => new("Hidden", "Members", "Connections", "Members", "Nobody", expectedVersion);

    [Fact]
    public async Task Saving_preferences_writes_exactly_one_preferences_changed_message_with_the_subject_and_version()
    {
        var fixture = new PrivacyPreferenceChangerFixture();

        var preference = await fixture.Changer.ChangeAsync(Alice, Hidden(), CancellationToken.None);

        var message = Assert.Single(fixture.Outbox.Messages);
        Assert.Equal((PrivacySafetyEventTypes.PrivacyPreferencesChanged, Alice, (Guid?)null, "1"), (message.EventType, message.SubjectUserId, message.RelatedUserId, message.Code));
        Assert.Equal(1, preference.Version);
    }

    [Fact]
    public async Task The_first_save_creates_the_preference_and_later_saves_update_it()
    {
        var fixture = new PrivacyPreferenceChangerFixture();

        await fixture.Changer.ChangeAsync(Alice, Hidden(), CancellationToken.None);
        var second = await fixture.Changer.ChangeAsync(Alice, Hidden(1), CancellationToken.None);

        Assert.Single(fixture.Preferences.Stored);
        Assert.Equal((2, 2, "2"), (second.Version, fixture.Outbox.Messages.Count, fixture.Outbox.Messages[^1].Code));
    }

    [Fact]
    public async Task Saving_audits_the_change_with_codes_only()
    {
        var fixture = new PrivacyPreferenceChangerFixture();

        await fixture.Changer.ChangeAsync(Alice, Hidden(), CancellationToken.None);

        var entry = Assert.Single(fixture.Audit.Entries);
        Assert.DoesNotContain("Hidden", entry.Result);
    }

    [Fact]
    public async Task An_unknown_audience_is_rejected_and_nothing_is_written()
    {
        var fixture = new PrivacyPreferenceChangerFixture();

        await Assert.ThrowsAsync<BusinessRuleException>(() => fixture.Changer.ChangeAsync(Alice, Hidden() with { LastSeenVisibility = "Friends" }, CancellationToken.None));

        Assert.Empty(fixture.Outbox.Messages);
        Assert.Empty(fixture.Preferences.Stored);
    }
}
