namespace Matrimony.Api.Errors;

public static class BusinessRuleStatusCodes
{
    private static readonly IReadOnlyDictionary<string, int> StatusByCode = new Dictionary<string, int>
    {
        ["member.forbidden"] = StatusCodes.Status403Forbidden,
        ["member.not_found"] = StatusCodes.Status404NotFound,
        ["member.concurrent_change"] = StatusCodes.Status409Conflict,
        ["member.conflict"] = StatusCodes.Status409Conflict,
        ["member.already_registered"] = StatusCodes.Status409Conflict,
    };

    public static int For(string code) => StatusByCode.GetValueOrDefault(code, StatusCodes.Status400BadRequest);
}
