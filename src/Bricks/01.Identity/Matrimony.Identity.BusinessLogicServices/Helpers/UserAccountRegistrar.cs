using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class UserAccountRegistrar(IUserAccountRepository users)
{
    public async Task<(UserAccount User, bool IsNewUser)> SignInAsync(string phoneNumber, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var existing = await users.FindByPhoneAsync(phoneNumber, cancellationToken);
        var user = existing ?? users.Add(UserAccount.Register(phoneNumber));
        user.EnsureCanSignIn();
        user.RecordSignIn(now);
        await users.SaveChangesAsync(cancellationToken);
        return (user, existing is null);
    }
}
