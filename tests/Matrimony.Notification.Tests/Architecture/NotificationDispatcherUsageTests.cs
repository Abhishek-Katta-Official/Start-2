namespace Matrimony.Notification.Tests.Architecture;

public sealed class NotificationDispatcherUsageTests
{
    private const string ProducerAwaitingInterestStory = "src/Bricks/07.Interest/Matrimony.Interest.BusinessLogicServices/Services/InterestNotificationSubscriber.cs";

    private static readonly string[] DeliveryOwners = ["src/Bricks/18.Notification/", "src/BuildingBlocks/Matrimony.Integrations/", "src/BuildingBlocks/Matrimony.Integrations.Abstractions/"];

    private static readonly string[] SecretSenders =
    [
        "src/Bricks/01.Identity/Matrimony.Identity.BusinessLogicServices/Helpers/ChallengeDelivery.cs",
        "src/Bricks/10.Tenant/Matrimony.Tenant.BusinessLogicServices/Helpers/InvitationIssuer.cs",
    ];

    private static readonly IReadOnlyList<string> DirectSenders =
        SourceTree.ListFilesMentioning("INotificationDispatcher", "INotificationChannel").Where(path => !DeliveryOwners.Any(owner => path.StartsWith(owner, StringComparison.Ordinal))).ToList();

    [Fact]
    public void OnlySecretSendersBypassTheNotificationBrick()
    {
        Assert.Empty(DirectSenders.Except([.. SecretSenders, ProducerAwaitingInterestStory]));
    }

    [Fact]
    public void EverySecretSenderOnTheAllowlistIsStillInUse()
    {
        Assert.Equal(SecretSenders, SecretSenders.Intersect(DirectSenders));
    }
}
