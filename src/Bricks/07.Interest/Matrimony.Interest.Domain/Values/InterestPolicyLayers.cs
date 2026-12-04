using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Values;

public sealed record InterestPolicyLayers(InterestPolicy? Platform, InterestPolicy? Tenant, InterestPolicy? Branch);
