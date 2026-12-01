using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.DTOs.Requests;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class LoginAttemptRecorder(ILoginAttemptRepository attempts, IIdentityUnitOfWork unitOfWork, IOptions<IdentityPolicyOptions> options, TimeProvider timeProvider)
{
    public UserAccount RecordSuccess(UserAccount user, string identifier, string method, ClientDevice device)
    {
        attempts.Add(LoginAttempt.Record(user.Id, identifier, method, true, null, device.ToSessionDevice(), timeProvider.GetUtcNow()));
        return user;
    }

    public async Task<Exception> RecordFailureAsync(UserAccount? user, string identifier, string method, string reason, ClientDevice device, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        attempts.Add(LoginAttempt.Record(user?.Id, identifier, method, false, reason, device.ToSessionDevice(), now));
        user?.RecordFailedSignIn(now, new AccountLockoutPolicy(options.Value.MaximumFailedAttempts, TimeSpan.FromMinutes(options.Value.LockoutMinutes)));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user?.IsLocked == true ? IdentityErrors.Locked(user.LockedUntil ?? now) : IdentityErrors.InvalidCredentials();
    }
}
