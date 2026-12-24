namespace Matrimony.SharedKernel.Matchmaking;

public sealed record AssistedMember(Guid MemberUserId, Guid MatchmakerId, Guid? BranchId, DateTimeOffset ChangedOn);
