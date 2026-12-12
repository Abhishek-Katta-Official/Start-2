namespace Matrimony.Payment.Domain.Values;

public sealed record PaymentScope(bool IsPlatformWide, IReadOnlyList<Guid> TenantIds, IReadOnlyList<Guid> BranchIds);
