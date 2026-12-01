using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Requests;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class PasswordSignInGuard(UserLookup lookup, IUserCredentialRepository credentials, PasswordHashing hashing, LoginAttemptRecorder recorder, TimeProvider timeProvider)
{
    public async Task<UserAccount> AuthenticateAsync(PasswordLoginRequest request, ClientDevice device, CancellationToken cancellationToken)
    {
        var contact = ContactNormalizer.TryNormalize(request.Identifier);
        var user = contact is null ? null : (await lookup.FindByContactAsync(contact, cancellationToken)).User;
        var failure = await FindFailureAsync(user, request.Password, cancellationToken);
        if (failure is not null) throw await recorder.RecordFailureAsync(user, contact?.Value ?? request.Identifier.Trim(), "Password", failure, device, cancellationToken);
        return recorder.RecordSuccess(user!, contact!.Value, "Password", device);
    }

    private async Task<string?> FindFailureAsync(UserAccount? user, string? password, CancellationToken cancellationToken) =>
        user is null ? "UnknownIdentifier"
        : !hashing.Verify(await credentials.FindByUserAsync(user.Id, cancellationToken), password) ? "InvalidPassword"
        : !user.CanSignInNow(timeProvider.GetUtcNow()) ? "AccountNotEligible"
        : null;
}
