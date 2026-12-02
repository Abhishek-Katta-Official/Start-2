using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record LifecycleTransition(IReadOnlySet<MemberAccountStatus> From, MemberAccountStatus To);
