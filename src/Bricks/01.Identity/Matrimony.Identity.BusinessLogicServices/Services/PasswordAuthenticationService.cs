using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class PasswordAuthenticationService(
    PasswordSignInGuard guard,
    SessionIssuer sessionIssuer,
    UserLookup lookup,
    ChallengeIssuer challengeIssuer,
    ChallengeVerifier verifier,
    CredentialWriter credentialWriter,
    IUserCredentialRepository credentials,
    PasswordHashing hashing) : IPasswordAuthenticationService
{
    private const string RecoveryMessage = "If an account uses that email or phone, we sent it a code.";

    public async Task<SessionResponse> SignInAsync(PasswordLoginRequest request, ClientDevice device, CancellationToken cancellationToken) =>
        await sessionIssuer.IssueAsync(await guard.AuthenticateAsync(request, device, cancellationToken), device, false, cancellationToken);

    public async Task<AcceptedResponse> ForgotAsync(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        var contact = ContactNormalizer.TryNormalize(request.Identifier);
        var (user, found) = contact is null ? (null, null) : await lookup.FindByContactAsync(contact, cancellationToken);
        return user is null || found is null
            ? new AcceptedResponse(RecoveryMessage, RecoveryDecoy.For(contact))
            : new AcceptedResponse(RecoveryMessage, await challengeIssuer.IssueAsync(user.Id, found.Id, ChallengePurpose.PasswordReset, new NormalizedContact(found.ContactType, found.NormalizedValue), cancellationToken));
    }

    public async Task<AcceptedResponse> ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var challenge = await verifier.VerifyAsync(request.ChallengeId, request.Code, [ChallengePurpose.PasswordReset], cancellationToken);
        var user = await lookup.RequireAsync(challenge.UserId, cancellationToken);
        await credentialWriter.ChangeAsync(user, request.NewPassword, null, cancellationToken);
        return new AcceptedResponse("Your password was reset and you were signed out everywhere. Sign in with your new password.", null);
    }

    public async Task<AcceptedResponse> ChangeAsync(Guid userId, Guid? sessionId, ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        var credential = await credentials.FindByUserAsync(userId, cancellationToken);
        if (credential is not null && !hashing.Verify(credential, request.CurrentPassword)) throw new BusinessRuleException("identity.current_password", "Your current password is incorrect.");
        await credentialWriter.ChangeAsync(user, request.NewPassword, sessionId, cancellationToken);
        return new AcceptedResponse("Password saved. Your other devices were signed out.", null);
    }
}
