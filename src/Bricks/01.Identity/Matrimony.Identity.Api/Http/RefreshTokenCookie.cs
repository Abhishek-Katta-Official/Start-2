using Microsoft.AspNetCore.Http;

namespace Matrimony.Identity.Api.Http;

public static class RefreshTokenCookie
{
    public const string Name = "matrimony_refresh";

    private const string CookiePath = "/api/identity";

    public static void Write(HttpContext http, string token, DateTimeOffset expiresOn) =>
        http.Response.Cookies.Append(Name, token, new CookieOptions { HttpOnly = true, Secure = http.Request.IsHttps, SameSite = SameSiteMode.Strict, Path = CookiePath, Expires = expiresOn });

    public static string? Read(HttpContext http) => http.Request.Cookies.TryGetValue(Name, out var token) ? token : null;

    public static void Clear(HttpContext http) =>
        http.Response.Cookies.Delete(Name, new CookieOptions { HttpOnly = true, Secure = http.Request.IsHttps, SameSite = SameSiteMode.Strict, Path = CookiePath });
}
