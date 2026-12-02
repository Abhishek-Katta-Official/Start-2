namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileCommand(Guid MemberUserId, ProfileActor Actor, int? ExpectedVersion = null);
