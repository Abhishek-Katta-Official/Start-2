using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserCredential : AuditableEntity
{
    public const string HashAlgorithm = "AspNetCoreIdentityV3";

    private UserCredential()
    {
    }

    public Guid UserId { get; private set; }

    public string PasswordHash { get; private set; } = string.Empty;

    public string PasswordHashAlgorithm { get; private set; } = HashAlgorithm;

    public DateTimeOffset PasswordChangedOn { get; private set; }

    public bool MustChangePassword { get; private set; }

    public static UserCredential Create(Guid userId, string passwordHash, DateTimeOffset now) =>
        new() { UserId = userId, PasswordHash = passwordHash, PasswordChangedOn = now };

    public void ChangePassword(string passwordHash, DateTimeOffset now)
    {
        PasswordHash = passwordHash;
        PasswordHashAlgorithm = HashAlgorithm;
        PasswordChangedOn = now;
        MustChangePassword = false;
    }
}
