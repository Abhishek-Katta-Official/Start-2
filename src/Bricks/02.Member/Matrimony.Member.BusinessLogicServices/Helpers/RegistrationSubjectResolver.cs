using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class RegistrationSubjectResolver(IMemberAccountRepository accounts, IUserDirectory users)
{
    public async Task<Guid> ResolveAsync(Guid actorUserId, RegistrationKind kind, Guid? requestedUserId, CancellationToken cancellationToken)
    {
        var subject = kind == RegistrationKind.Self ? actorUserId : requestedUserId ?? throw new BusinessRuleException("member.subject_required", "Choose the person this membership is for.");
        if (!await IsAllowedSubjectAsync(actorUserId, kind, subject, cancellationToken)) throw MemberErrors.Forbidden();
        if (await accounts.FindByUserAsync(subject, cancellationToken) is { } existing) throw MemberErrors.AlreadyRegistered(existing.MemberNumber);
        return subject;
    }

    private async Task<bool> IsAllowedSubjectAsync(Guid actorUserId, RegistrationKind kind, Guid subject, CancellationToken cancellationToken) => kind switch
    {
        RegistrationKind.Self => true,
        RegistrationKind.FamilyManaged => subject != actorUserId && await users.WasCreatedByAsync(subject, actorUserId, cancellationToken),
        _ => await users.ExistsAsync(subject, cancellationToken)
    };
}
