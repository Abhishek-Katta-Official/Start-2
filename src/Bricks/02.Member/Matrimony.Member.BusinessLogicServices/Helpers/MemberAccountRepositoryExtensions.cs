using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public static class MemberAccountRepositoryExtensions
{
    public static async Task<MemberAccount> FindOrStartAsync(this IMemberAccountRepository repository, Guid userId, ProfileFor profileFor, CancellationToken cancellationToken) =>
        await repository.FindByUserAsync(userId, cancellationToken) ?? repository.Add(MemberAccount.Start(userId, profileFor));

    public static async Task<MemberAccount> RequireByUserAsync(this IMemberAccountRepository repository, Guid userId, CancellationToken cancellationToken) =>
        await repository.FindByUserAsync(userId, cancellationToken)
        ?? throw new BusinessRuleException("member.not_started", "Start your profile first by choosing who it is for.");

    public static async Task<MemberAccount> SaveAsync(this IMemberAccountRepository repository, MemberAccount member, CancellationToken cancellationToken)
    {
        await repository.SaveChangesAsync(cancellationToken);
        return member;
    }
}
