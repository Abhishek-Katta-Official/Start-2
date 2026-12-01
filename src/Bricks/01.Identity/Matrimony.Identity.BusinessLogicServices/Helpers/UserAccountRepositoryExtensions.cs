using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class UserAccountRepositoryExtensions
{
    public static async Task<UserAccount> RequireAsync(this IUserAccountRepository repository, Guid id, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken) ?? throw new BusinessRuleException("identity.not_found", "That user was not found.");

    public static async Task<(UserAccount User, bool IsExisting)> FindOrRegisterAsync(this IUserAccountRepository repository, string phoneNumber, CancellationToken cancellationToken)
    {
        var existing = await repository.FindByPhoneAsync(phoneNumber, cancellationToken);
        var user = existing ?? repository.Add(UserAccount.Register(phoneNumber));
        await repository.SaveChangesAsync(cancellationToken);
        return (user, existing is not null);
    }
}
