using Matrimony.Search.Domain.Values;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Search.Api.Helpers;

public sealed record SearchTargetReader(Func<HttpContext, SearchTarget> Read);
