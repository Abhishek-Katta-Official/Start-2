using Matrimony.Matchmaker.Domain.Enums;

namespace Matrimony.Matchmaker.Domain.Values;

public sealed record DelegationGrant(IReadOnlyList<string> Actions, int Days, DelegationMethod Method, string? Note, Guid GrantedByUserId);
