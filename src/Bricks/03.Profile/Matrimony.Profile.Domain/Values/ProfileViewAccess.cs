namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileViewAccess(bool CanView, bool IncludesPrivateFields)
{
    public static readonly ProfileViewAccess Full = new(true, true);
}
