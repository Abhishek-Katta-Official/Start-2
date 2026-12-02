namespace Matrimony.Profile.Domain.Rules;

public static class FieldChecks
{
    public static void EnsureAll(params (bool IsBroken, string FieldCode, string Message)[] checks)
    {
        var broken = checks.FirstOrDefault(check => check.IsBroken);
        if (broken.IsBroken) throw ProfileErrors.InvalidField(broken.FieldCode, broken.Message);
    }
}
