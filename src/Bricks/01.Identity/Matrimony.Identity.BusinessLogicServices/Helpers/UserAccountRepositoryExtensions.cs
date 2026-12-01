using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public static class UserAccountRepositoryExtensions
{
    public static async Task<UserAccount> RequireAsync(this IUserAccountRepository repository, Guid id, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken) ?? throw new BusinessRuleException("identity.not_found", "That user was not found.");
}
