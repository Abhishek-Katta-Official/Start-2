using Matrimony.Interest.DTOs.Requests;

namespace Matrimony.Interest.DTOs.Responses;

public sealed record EffectiveInterestPolicyResponse(string Version, InterestPolicyValues Settings);
