using Matrimony.Member.Domain.Rules;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public static class ReasonText
{
    public static string Require(string? reason) => string.IsNullOrWhiteSpace(reason) ? throw MemberErrors.ReasonRequired() : reason.Trim();
}
