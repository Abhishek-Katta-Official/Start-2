using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record RestrictionIssue(Guid SubjectUserId, RestrictionType Type, string ReasonCode, Guid? ModerationCaseId, Guid IssuedByUserId, int? DurationDays);
