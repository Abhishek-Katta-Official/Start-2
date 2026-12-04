using Matrimony.Preferences.Domain.Values;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Preferences.Api.Helpers;

public sealed record PreferenceTarget(Func<HttpContext, PreferenceCommand> Read);
