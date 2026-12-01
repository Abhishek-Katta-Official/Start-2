using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class ContactVerificationCompleter(IUserContactRepository contacts, UserLookup lookup, TimeProvider timeProvider)
{
    public async Task<(UserAccount User, UserContact Contact)> CompleteAsync(VerificationChallenge challenge, CancellationToken cancellationToken)
    {
        var contact = await contacts.FindAsync(challenge.UserContactId ?? Guid.Empty, cancellationToken) ?? throw IdentityErrors.ChallengeInvalid();
        var user = await lookup.RequireAsync(challenge.UserId, cancellationToken);
        contact.Verify(timeProvider.GetUtcNow());
        user.MarkContactVerified(contact.ContactType, contact.NormalizedValue);
        return (user, contact);
    }
}
