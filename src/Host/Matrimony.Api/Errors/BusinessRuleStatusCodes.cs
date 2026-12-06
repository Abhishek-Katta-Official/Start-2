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
        ["profile.not_found"] = StatusCodes.Status404NotFound,
        ["profile.media_not_found"] = StatusCodes.Status404NotFound,
        ["profile.forbidden"] = StatusCodes.Status403Forbidden,
        ["profile.already_exists"] = StatusCodes.Status409Conflict,
        ["profile.concurrent_change"] = StatusCodes.Status409Conflict,
        ["profile.conflict"] = StatusCodes.Status409Conflict,
        ["preferences.not_found"] = StatusCodes.Status404NotFound,
        ["preferences.criterion_not_found"] = StatusCodes.Status404NotFound,
        ["preferences.version_not_found"] = StatusCodes.Status404NotFound,
        ["preferences.template_not_found"] = StatusCodes.Status404NotFound,
        ["preferences.forbidden"] = StatusCodes.Status403Forbidden,
        ["preferences.already_exists"] = StatusCodes.Status409Conflict,
        ["preferences.concurrent_change"] = StatusCodes.Status409Conflict,
        ["preferences.conflict"] = StatusCodes.Status409Conflict,
        ["interest.not_found"] = StatusCodes.Status404NotFound,
        ["interest.connection_not_found"] = StatusCodes.Status404NotFound,
        ["interest.policy_not_found"] = StatusCodes.Status404NotFound,
        ["interest.forbidden"] = StatusCodes.Status403Forbidden,
        ["interest.not_authorized"] = StatusCodes.Status403Forbidden,
        ["interest.concurrency_conflict"] = StatusCodes.Status409Conflict,
        ["interest.already_accepted"] = StatusCodes.Status409Conflict,
        ["search.forbidden"] = StatusCodes.Status403Forbidden,
        ["search.saved_not_found"] = StatusCodes.Status404NotFound,
        ["search.history_not_found"] = StatusCodes.Status404NotFound,
        ["tenant.not_found"] = StatusCodes.Status404NotFound,
        ["tenant.invitation_not_found"] = StatusCodes.Status404NotFound,
        ["tenant.provisioning_not_found"] = StatusCodes.Status404NotFound,
        ["tenant.forbidden"] = StatusCodes.Status403Forbidden,
        ["tenant.suspended"] = StatusCodes.Status403Forbidden,
        ["tenant.code_taken"] = StatusCodes.Status409Conflict,
        ["tenant.invalid_transition"] = StatusCodes.Status409Conflict,
        ["tenant.not_ready"] = StatusCodes.Status409Conflict,
        ["tenant.concurrent_change"] = StatusCodes.Status409Conflict,
        ["tenant.conflict"] = StatusCodes.Status409Conflict,
        ["tenant.closed"] = StatusCodes.Status409Conflict,
        ["identity.tenant_suspended"] = StatusCodes.Status403Forbidden,
    };

    public static int For(string code) => StatusByCode.GetValueOrDefault(code, StatusCodes.Status400BadRequest);
}
