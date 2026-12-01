using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.Domain.Values;

public sealed record NormalizedContact(ContactType Type, string Value);
