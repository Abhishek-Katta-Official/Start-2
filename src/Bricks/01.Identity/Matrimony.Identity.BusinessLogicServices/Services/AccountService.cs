using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class AccountService(
    UserLookup lookup,
    IUserContactRepository contacts,
    AccountRegistrar registrar,
    ChallengeIssuer challengeIssuer,
    ChallengeVerifier verifier,
    ContactVerificationCompleter completer,
    ContactManager contactManager,
    CredentialLookup credentials,
    EffectiveAccessResolver resolver,
    IIdentityUnitOfWork unitOfWork) : IAccountService
{
    private static readonly ChallengePurpose[] VerificationPurposes = [ChallengePurpose.EmailVerification, ChallengePurpose.PhoneVerification];

    public async Task<CurrentUserResponse> UpdateAsync(Guid userId, UpdateMyAccountRequest request, CancellationToken cancellationToken)
    {
        var user = await lookup.RequireAsync(userId, cancellationToken);
        user.ChangeDisplayName(request.DisplayName);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return user.MapToCurrentUser(await credentials.HasPasswordAsync(userId, cancellationToken));
    }

    public async Task<IReadOnlyList<ContactResponse>> ListContactsAsync(Guid userId, CancellationToken cancellationToken) =>
        (await contacts.ListByUserAsync(userId, cancellationToken)).MapToResponses(false);

    public async Task<ChallengeResponse> AddContactAsync(Guid userId, AddContactRequest request, CancellationToken cancellationToken)
    {
        var contact = ContactNormalizer.Normalize(request.Identifier);
        await registrar.EnsureAvailableAsync(contact, cancellationToken);
        var created = contacts.Add(UserContact.Add(userId, contact.Type, request.Identifier, contact.Value, false));
        return await challengeIssuer.IssueAsync(userId, created.Id, ChallengePurposes.VerificationFor(contact.Type), contact, cancellationToken);
    }

    public async Task<IReadOnlyList<ContactResponse>> VerifyContactAsync(Guid userId, VerifyChallengeRequest request, CancellationToken cancellationToken)
    {
        var challenge = await verifier.VerifyAsync(request.ChallengeId, request.Code, VerificationPurposes, cancellationToken);
        if (challenge.UserId != userId) throw IdentityErrors.ChallengeInvalid();
        await completer.CompleteAsync(challenge, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ListContactsAsync(userId, cancellationToken);
    }

    public async Task<IReadOnlyList<ContactResponse>> MakePrimaryAsync(Guid userId, Guid contactId, CancellationToken cancellationToken)
    {
        await contactManager.MakePrimaryAsync(userId, contactId, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ListContactsAsync(userId, cancellationToken);
    }

    public async Task<IReadOnlyList<ContactResponse>> RemoveContactAsync(Guid userId, Guid contactId, CancellationToken cancellationToken)
    {
        await contactManager.RemoveAsync(userId, contactId, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await ListContactsAsync(userId, cancellationToken);
    }

    public async Task<EffectivePermissionsResponse> ReadPermissionsAsync(Guid userId, CancellationToken cancellationToken) =>
        (await resolver.ResolveAsync(userId, cancellationToken)).MapToResponse();
}
