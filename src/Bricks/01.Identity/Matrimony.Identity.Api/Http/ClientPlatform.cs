using Microsoft.AspNetCore.Http;

namespace Matrimony.Identity.Api.Http;

public static class ClientPlatform
{
    public const string HeaderName = "X-Client-Platform";

    public static bool IsNative(this HttpContext http) =>
        http.Request.Headers[HeaderName].ToString() is "ios" or "android" or "native";
}
