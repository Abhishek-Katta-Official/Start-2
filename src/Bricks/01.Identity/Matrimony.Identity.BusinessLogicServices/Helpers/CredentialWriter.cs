using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel.Notifications;
using Microsoft.Extensions.Logging;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class CredentialWriter(IUserCredentialRepository credentials, PasswordPolicy policy, PasswordHashing hashing, SessionLimiter sessions, IIdentityUnitOfWork unitOfWork, INotificationRequestPublisher notifications, TimeProvider timeProvider, ILogger<CredentialWriter> logger)
{
    public void Create(UserAccount user, string? password, string? identifier)
    {
        var now = timeProvider.GetUtcNow();
        credentials.Add(UserCredential.Create(user.Id, hashing.Hash(policy.Validate(password, identifier)), now));
        user.RecordPasswordChange(now);
    }

    public async Task ChangeAsync(UserAccount user, string? password, Guid? keepSessionId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var hash = hashing.Hash(policy.Validate(password, user.Email ?? user.PhoneNumber));
        await StoreAsync(user, hash, now, cancellationToken);
        await sessions.RevokeAllAsync(user.Id, keepSessionId, now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await AnnounceAsync(user, now);
    }

    private async Task AnnounceAsync(UserAccount user, DateTimeOffset changedOn)
    {
        try
        {
            await notifications.PublishAsync(PasswordChangedNotice.For(user, changedOn), CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The password of user {UserId} changed, but the security notice could not be requested", user.Id);
        }
    }

    private async Task StoreAsync(UserAccount user, string hash, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var existing = await credentials.FindByUserAsync(user.Id, cancellationToken);
        if (existing is null) credentials.Add(UserCredential.Create(user.Id, hash, now));
        existing?.ChangePassword(hash, now);
        user.RecordPasswordChange(now);
    }
}
