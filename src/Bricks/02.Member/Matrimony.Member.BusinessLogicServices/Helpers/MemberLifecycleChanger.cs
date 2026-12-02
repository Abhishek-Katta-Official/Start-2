using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberLifecycleChanger(IMemberStatusHistoryRepository history)
{
    public MemberStatusHistory Apply(MemberAccount member, LifecycleAction action, StatusReason reason, ChangeContext context)
    {
        if (string.IsNullOrWhiteSpace(reason.ReasonCode)) throw MemberErrors.ReasonRequired();
        return history.Add(member.Apply(action, reason with { ReasonCode = reason.ReasonCode.Trim().ToUpperInvariant() }, context));
    }
}
