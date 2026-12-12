using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.BusinessLogicServices.Services;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.PrivacySafety.Tests.Fakes;
using Matrimony.SharedKernel.Safety;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class ActivityVisibilityTests
{
    [Theory]
    [InlineData(AudienceVisibility.Everyone, ActivityAudience.Everyone)]
    [InlineData(AudienceVisibility.Members, ActivityAudience.Members)]
    [InlineData(AudienceVisibility.Connections, ActivityAudience.Connections)]
    [InlineData(AudienceVisibility.Nobody, ActivityAudience.Nobody)]
    public void Every_last_seen_visibility_maps_to_the_same_activity_audience(AudienceVisibility visibility, ActivityAudience expected)
    {
        Assert.Equal(expected, visibility.MapToActivityAudience());
    }

    [Fact]
    public void Every_audience_visibility_value_has_an_activity_audience_with_the_same_name()
    {
        Assert.All(Enum.GetValues<AudienceVisibility>(), visibility => Assert.Equal(visibility.ToString(), visibility.MapToActivityAudience().ToString()));
    }

    [Fact]
    public void A_member_without_a_stored_preference_gets_the_connections_default()
    {
        var audiences = new[] { Alice }.MapToActivityAudiences(new Dictionary<Guid, AudienceVisibility>());

        Assert.Equal(ActivityAudience.Connections, audiences[Alice]);
    }

    [Fact]
    public async Task The_reader_returns_the_stored_last_seen_audience_and_the_default_for_others()
    {
        var preferences = new FakePrivacyPreferenceRepository();
        var preference = PrivacyPreference.CreateDefault(Alice, Now);
        preference.Apply(new PrivacySettings(ProfileDiscoverability.PublicToEligible, AudienceVisibility.Members, AudienceVisibility.Connections, AudienceVisibility.Members, AudienceVisibility.Nobody), Now);
        preferences.Add(preference);

        var audiences = await new ActivityVisibilityReader(preferences).ListAudiencesAsync([Alice, Bob, Bob], CancellationToken.None);

        Assert.Equal((2, ActivityAudience.Nobody, ActivityAudience.Connections), (audiences.Count, audiences[Alice], audiences[Bob]));
    }

    [Fact]
    public async Task The_reader_returns_nothing_for_an_empty_request()
    {
        Assert.Empty(await new ActivityVisibilityReader(new FakePrivacyPreferenceRepository()).ListAudiencesAsync([], CancellationToken.None));
    }
}
