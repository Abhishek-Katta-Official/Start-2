using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Values;

public sealed record StatusChange(BureauTenantStatus? From, BureauTenantStatus To, string Action);
