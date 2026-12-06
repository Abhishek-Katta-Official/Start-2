using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Values;

public sealed record TenantTransition(IReadOnlySet<BureauTenantStatus> From, BureauTenantStatus To, string EventType, bool RequiresReason);
