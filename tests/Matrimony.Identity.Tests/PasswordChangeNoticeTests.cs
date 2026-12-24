using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel.Notifications;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.Tests;

public sealed class PasswordChangeNoticeTests
{
    private const string NewPassword = "Correct-Horse-7!";

    private static readonly DateTimeOffset Now = new(2026, 12, 24, 9, 0, 0, TimeSpan.Zero);

    private readonly List<string> journal = [];

    private readonly UserAccount user = UserAccount.Register("9000000009");

    [Fact]
    public async Task PasswordChange_RequestsTheSecurityNoticeAfterTheSave()
    {
        var publisher = new JournalingRequestPublisher(journal);
        await ChangeAsync(new JournalingUnitOfWork(journal), publisher, CancellationToken.None);

        var request = Assert.Single(publisher.Requests);
        Assert.Equal([JournalingUnitOfWork.Saved, "identity.password_changed"], journal);
        Assert.Equal((NotificationSourceModules.Identity, user.Id, "/account", Now), (request.SourceModule, request.RecipientUserId, request.DeepLink, request.OccurredOn));
        Assert.Empty(request.Variables);
    }

    [Fact]
    public async Task FailedSave_RequestsNothing()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => ChangeAsync(new JournalingUnitOfWork(journal, fails: true), new JournalingRequestPublisher(journal), CancellationToken.None));

        Assert.Empty(journal);
    }

    [Fact]
    public async Task UnavailableNotifications_DoNotFailASavedPasswordChange()
    {
        await ChangeAsync(new JournalingUnitOfWork(journal), new JournalingRequestPublisher(journal, fails: true), CancellationToken.None);

        Assert.Equal(Now, user.PasswordChangedOn);
    }

    [Fact]
    public async Task DroppedConnection_DoesNotSuppressTheNotice()
    {
        var publisher = new JournalingRequestPublisher(journal);
        await ChangeAsync(new JournalingUnitOfWork(journal), publisher, new CancellationToken(canceled: true));

        Assert.Single(publisher.Requests);
    }

    [Fact]
    public void SourceEvent_IsStablePerChangeAndDiffersBetweenChanges()
    {
        Assert.Equal(PasswordChangedNotice.For(user, Now).SourceEventId, PasswordChangedNotice.For(user, Now).SourceEventId);
        Assert.NotEqual(PasswordChangedNotice.For(user, Now).SourceEventId, PasswordChangedNotice.For(user, Now.AddMinutes(1)).SourceEventId);
    }

    private Task ChangeAsync(IIdentityUnitOfWork unitOfWork, INotificationRequestPublisher publisher, CancellationToken cancellationToken)
    {
        var options = Options.Create(new IdentityPolicyOptions());
        var writer = new CredentialWriter(new FakeUserCredentialRepository(), new PasswordPolicy(options), new PasswordHashing(), new SessionLimiter(new FakeUserSessionRepository(), options), unitOfWork, publisher, new FixedTimeProvider(Now), NullLogger<CredentialWriter>.Instance);
        return writer.ChangeAsync(user, NewPassword, null, cancellationToken);
    }
}
