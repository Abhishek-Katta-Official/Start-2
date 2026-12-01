using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class CredentialWriter(IUserCredentialRepository credentials, PasswordPolicy policy, PasswordHashing hashing, SessionLimiter sessions, IIdentityUnitOfWork unitOfWork, INotificationDispatcher notifications, TimeProvider timeProvider)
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
        await notifications.DispatchAsync(PasswordChangedNotice.For(user), cancellationToken);
    }

    private async Task StoreAsync(UserAccount user, string hash, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var existing = await credentials.FindByUserAsync(user.Id, cancellationToken);
        if (existing is null) credentials.Add(UserCredential.Create(user.Id, hash, now));
        existing?.ChangePassword(hash, now);
        user.RecordPasswordChange(now);
    }
}
