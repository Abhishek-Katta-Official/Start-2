using Matrimony.Interest.Domain.Values;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Interest.Api.Helpers;

public sealed record InterestTarget(Func<HttpContext, InterestActor> Read);
