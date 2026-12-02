using Matrimony.Member.Domain.Enums;

namespace Matrimony.Member.Domain.Values;

public sealed record ConsentDecision(ConsentType Type, bool IsGranted);
