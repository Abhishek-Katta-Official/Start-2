using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests;

public sealed class NotificationPreferenceServiceTests
{
    private static readonly Guid UserId = NotificationTestData.RecipientUserId;

    [Fact]
    public async Task Read_WithoutSavedPreferences_ReturnsTheDefaultsForOfferedChannels()
    {
        var response = await new PreferenceServiceFixture().CreateService().ReadMineAsync(UserId, CancellationToken.None);

        Assert.Equal((0, "InApp,Email,Sms"), (response.Version, string.Join(',', response.Channels)));
        Assert.Equal(["Security:InApp", "Security:Email", "Security:Sms", "Transactional:InApp"], response.Preferences.Where(item => item.IsLocked).Select(item => $"{item.Category}:{item.Channel}"));
        Assert.DoesNotContain(response.Preferences, item => item.Category == "Marketing" && item.IsEnabled);
    }

    [Fact]
    public async Task Update_StoresOnlyTheChangedChoiceAndAdvancesTheVersion()
    {
        var fixture = new PreferenceServiceFixture();
        var request = new UpdateNotificationPreferencesRequest(0, [new("Service", "Email", true), new("Service", "InApp", true), new("Security", "Email", true)]);

        var response = await fixture.CreateService().UpdateMineAsync(UserId, request, CancellationToken.None);

        Assert.Equal(1, response.Version);
        Assert.Equal("Email", Assert.Single(fixture.Intake.Preferences.Preferences).Channel.ToString());
        Assert.Equal(NotificationEventTypes.NotificationPreferencesChanged, Assert.Single(fixture.Intake.Outbox.Messages).EventType);
    }

    [Theory]
    [InlineData("Security", "Email", NotificationErrorCodes.PreferenceLocked)]
    [InlineData("Service", "Push", NotificationErrorCodes.InvalidChannel)]
    [InlineData("Service", "1", NotificationErrorCodes.InvalidChannel)]
    [InlineData("Gossip", "Email", NotificationErrorCodes.InvalidCategory)]
    public async Task Update_RefusedChange_ChangesNothing(string category, string channel, string expectedCode)
    {
        var fixture = new PreferenceServiceFixture();

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => fixture.CreateService().UpdateMineAsync(UserId, PreferenceServiceFixture.Change(0, category, channel, false), CancellationToken.None));

        Assert.Equal(expectedCode, exception.Code);
        Assert.Equal((0, 0, 0), (fixture.Intake.UnitOfWork.SaveCount, fixture.Intake.Preferences.Settings.Count, fixture.Intake.Preferences.Preferences.Count));
    }

    [Fact]
    public async Task Update_WithAnEmptyEntry_IgnoresIt()
    {
        var fixture = new PreferenceServiceFixture();

        await fixture.CreateService().UpdateMineAsync(UserId, new UpdateNotificationPreferencesRequest(0, [null!, new("Service", "Email", true)]), CancellationToken.None);

        Assert.Equal("Email", Assert.Single(fixture.Intake.Preferences.Preferences).Channel.ToString());
    }

    [Fact]
    public async Task Update_WithAStaleVersion_IsAConcurrentChange()
    {
        var service = new PreferenceServiceFixture().CreateService();
        await service.UpdateMineAsync(UserId, PreferenceServiceFixture.Change(0, "Service", "Email", true), CancellationToken.None);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => service.UpdateMineAsync(UserId, PreferenceServiceFixture.Change(0, "Service", "Sms", true), CancellationToken.None));

        Assert.Equal(NotificationOutcomeCodes.ConcurrentChange, exception.Code);
    }

    [Fact]
    public async Task Update_LosingTheFirstSaveRace_IsAConcurrentChange()
    {
        var fixture = new PreferenceServiceFixture();
        fixture.Intake.UnitOfWork.FailsAsDuplicate = true;

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => fixture.CreateService().UpdateMineAsync(UserId, PreferenceServiceFixture.Change(0, "Service", "Email", true), CancellationToken.None));

        Assert.Equal(NotificationOutcomeCodes.ConcurrentChange, exception.Code);
    }
}
