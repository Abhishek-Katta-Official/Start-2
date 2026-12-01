using Matrimony.Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class PasswordHashing
{
    private readonly PasswordHasher<UserCredential> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(UserCredential? credential, string? password) =>
        credential is not null
        && !string.IsNullOrEmpty(password)
        && _hasher.VerifyHashedPassword(credential, credential.PasswordHash, password) != PasswordVerificationResult.Failed;
}
