using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.Tests.Fakes;
using Matrimony.SharedKernel;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class PrivacyCentreTests
{
    private static readonly Guid Carol = Guid.Parse("019b0000-0000-7000-8000-0000000ca201");

    [Fact]
    public void A_save_on_the_latest_version_is_accepted()
    {
        PrivacyPreferenceRules.EnsureExpectedVersion(3, 3);
    }

    [Fact]
    public void A_save_without_an_expected_version_is_refused_as_invalid()
    {
        Assert.Equal("privacy_safety.expected_version_required", Assert.Throws<BusinessRuleException>(() => PrivacyPreferenceRules.EnsureExpectedVersion(3, null)).Code);
    }

    [Fact]
    public void A_save_on_a_stale_version_is_refused_as_a_conflict()
    {
        Assert.Equal("privacy_safety.conflict", Assert.Throws<BusinessRuleException>(() => PrivacyPreferenceRules.EnsureExpectedVersion(4, 3)).Code);
    }

    [Fact]
    public async Task A_stale_save_changes_nothing_and_publishes_nothing()
    {
        var fixture = new PrivacyPreferenceChangerFixture();
        await fixture.Changer.ChangeAsync(Alice, new UpdatePrivacyPreferencesRequest("Hidden", "Members", "Connections", "Members", "Nobody", 0), CancellationToken.None);

        await Assert.ThrowsAsync<BusinessRuleException>(() => fixture.Changer.ChangeAsync(Alice, new UpdatePrivacyPreferencesRequest("PublicToEligible", "Everyone", "Everyone", "Everyone", "Everyone", 0), CancellationToken.None));

        Assert.Equal((1, "Hidden", 1), (fixture.Preferences.Stored[0].Version, fixture.Preferences.Stored[0].ProfileDiscoverability.ToString(), fixture.Outbox.Messages.Count));
    }

    [Fact]
    public void The_blocked_member_is_shown_by_display_name()
    {
        var response = MemberBlock.Create(Alice, Bob, null, null, Now).MapToResponse(new Dictionary<Guid, string> { [Bob] = " Bob K. " });

        Assert.Equal((Bob, "Bob K.", Now), (response.BlockedUserId, response.BlockedDisplayName, response.BlockedOn));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void A_missing_display_name_falls_back_to_member(string? name)
    {
        var names = name is null ? new Dictionary<Guid, string>() : new Dictionary<Guid, string> { [Bob] = name };

        Assert.Equal(MemberBlockMapper.FallbackDisplayName, MemberBlock.Create(Alice, Bob, null, null, Now).MapToResponse(names).BlockedDisplayName);
    }

    [Fact]
    public async Task The_namer_reads_all_names_in_one_call_and_skips_the_call_for_no_blocks()
    {
        var reader = new FakeUserDisplayNameReader(new Dictionary<Guid, string> { [Bob] = "Bob", [Moderator] = "Not blocked" });
        var namer = new BlockedMemberNamer(new FakeSearchCandidateSource(new Dictionary<Guid, string>()), reader);

        var responses = await namer.MapAsync([MemberBlock.Create(Alice, Bob, null, null, Now), MemberBlock.Create(Alice, Carol, null, null, Now)], CancellationToken.None);
        await namer.MapAsync([], CancellationToken.None);

        Assert.Equal((1, "Bob", "Member"), (reader.CallCount, responses[0].BlockedDisplayName, responses[1].BlockedDisplayName));
    }

    [Fact]
    public async Task The_profile_name_is_preferred_and_identity_is_asked_only_for_members_without_one()
    {
        var reader = new FakeUserDisplayNameReader(new Dictionary<Guid, string> { [Bob] = "Bob Kumar", [Carol] = "Carol Rao" });
        var namer = new BlockedMemberNamer(new FakeSearchCandidateSource(new Dictionary<Guid, string> { [Bob] = "Bob K.", [Carol] = "Member" }), reader);

        var responses = await namer.MapAsync([MemberBlock.Create(Alice, Bob, null, null, Now), MemberBlock.Create(Alice, Carol, null, null, Now)], CancellationToken.None);

        Assert.Equal((1, "Bob K.", "Carol Rao"), (reader.CallCount, responses[0].BlockedDisplayName, responses[1].BlockedDisplayName));
    }

    [Fact]
    public async Task Identity_is_not_asked_when_every_blocked_member_has_a_profile_name()
    {
        var reader = new FakeUserDisplayNameReader(new Dictionary<Guid, string>());
        var namer = new BlockedMemberNamer(new FakeSearchCandidateSource(new Dictionary<Guid, string> { [Bob] = "Bob K." }), reader);

        var responses = await namer.MapAsync([MemberBlock.Create(Alice, Bob, null, null, Now)], CancellationToken.None);

        Assert.Equal((0, "Bob K."), (reader.CallCount, responses[0].BlockedDisplayName));
    }

    [Theory]
    [InlineData("Bob K.", "Bob Kumar", "Bob K.")]
    [InlineData(null, "Bob Kumar", "Bob Kumar")]
    [InlineData("Member", "  Bob Kumar ", "Bob Kumar")]
    [InlineData("  ", null, "Member")]
    [InlineData(null, "Member", "Member")]
    public void The_display_name_prefers_a_real_profile_name_then_identity_then_the_placeholder(string? profileName, string? identityName, string expected) =>
        Assert.Equal(expected, DisplayNameRules.Choose(profileName, identityName));

    [Fact]
    public void Withdrawing_a_consent_twice_is_an_invalid_transition()
    {
        var record = GrantedRecord();
        record.Withdraw(Now);

        Assert.Equal("privacy_safety.invalid_transition", Assert.Throws<BusinessRuleException>(() => ConsentRules.EnsureCanWithdraw(Purpose(), record, Now)).Code);
    }

    [Fact]
    public void Withdrawing_an_expired_consent_is_an_invalid_transition()
    {
        Assert.Equal("privacy_safety.invalid_transition", Assert.Throws<BusinessRuleException>(() => ConsentRules.EnsureCanWithdraw(Purpose(), GrantedRecord(validityDays: 30), Now.AddDays(31))).Code);
    }
}
