namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceCommand(Guid MemberUserId, PreferenceActor Actor, int? ExpectedRevision);
