using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.SharedKernel;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class PasswordPolicy(IOptions<IdentityPolicyOptions> options)
{
    public string Validate(string? password, string? identifier)
    {
        var value = password ?? string.Empty;
        var problems = ListProblems(value, identifier).ToList();
        return problems.Count == 0
            ? value
            : throw new BusinessRuleException("identity.weak_password", "The password does not meet the requirements.", problems);
    }

    private IEnumerable<string> ListProblems(string password, string? identifier)
    {
        if (password.Length < options.Value.PasswordMinimumLength) yield return $"Use at least {options.Value.PasswordMinimumLength} characters.";
        if (password.Distinct().Count() < 4) yield return "Use a mix of different characters.";
        if (!string.IsNullOrWhiteSpace(identifier) && password.Contains(identifier.Trim(), StringComparison.OrdinalIgnoreCase)) yield return "Don't include your email or phone number.";
    }
}
