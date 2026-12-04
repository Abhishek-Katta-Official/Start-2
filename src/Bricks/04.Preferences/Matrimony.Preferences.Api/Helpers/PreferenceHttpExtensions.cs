using Microsoft.AspNetCore.Http;

namespace Matrimony.Preferences.Api.Helpers;

public static class PreferenceHttpExtensions
{
    public static int? ReadExpectedRevision(this HttpContext http) =>
        int.TryParse(http.Request.Headers.IfMatch.ToString().Replace("W/", string.Empty).Trim('"', ' '), out var revision) ? revision : null;
}
