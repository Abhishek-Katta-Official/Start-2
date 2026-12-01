using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class RegistrationService(
    AccountRegistrar registrar,
    CredentialWriter credentialWriter,
    ChallengeIssuer challengeIssuer,
    ChallengeVerifier verifier,
    ContactVerificationCompleter completer,
    SessionIssuer sessionIssuer,
    IVerificationChallengeRepository challenges,
    IUserContactRepository contacts) : IRegistrationService
{
    private static readonly ChallengePurpose[] VerificationPurposes = [ChallengePurpose.EmailVerification, ChallengePurpose.PhoneVerification];

    public async Task<ChallengeResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        RegistrationRules.EnsureTermsAccepted(request.AcceptTerms);
        var contact = ContactNormalizer.Normalize(request.Identifier);
        var (user, created) = await registrar.CreatePendingAsync(request.DisplayName, contact, cancellationToken);
        credentialWriter.Create(user, request.Password, contact.Value);
        return await challengeIssuer.IssueAsync(user.Id, created.Id, ChallengePurposes.VerificationFor(contact.Type), contact, cancellationToken);
    }

    public async Task<SessionResponse> VerifyAsync(VerifyChallengeRequest request, ClientDevice device, CancellationToken cancellationToken)
    {
        var challenge = await verifier.VerifyAsync(request.ChallengeId, request.Code, VerificationPurposes, cancellationToken);
        var (user, _) = await completer.CompleteAsync(challenge, cancellationToken);
        return await sessionIssuer.IssueAsync(user, device, true, cancellationToken);
    }

    public async Task<ChallengeResponse> ResendAsync(ResendChallengeRequest request, CancellationToken cancellationToken)
    {
        var previous = await challenges.FindAsync(request.ChallengeId, cancellationToken) ?? throw IdentityErrors.ChallengeInvalid();
        var contact = await contacts.FindAsync(previous.UserContactId ?? Guid.Empty, cancellationToken) ?? throw IdentityErrors.ChallengeInvalid();
        RegistrationRules.EnsureNotVerified(contact.IsVerified);
        return await challengeIssuer.IssueAsync(previous.UserId, contact.Id, previous.Purpose, new NormalizedContact(contact.ContactType, contact.NormalizedValue), cancellationToken);
    }
}
