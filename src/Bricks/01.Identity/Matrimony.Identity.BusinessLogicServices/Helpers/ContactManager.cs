using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class ContactManager(IUserContactRepository contacts, UserLookup lookup)
{
    public async Task MakePrimaryAsync(Guid userId, Guid contactId, CancellationToken cancellationToken)
    {
        var all = await contacts.ListByUserAsync(userId, cancellationToken);
        var contact = all.FirstOrDefault(item => item.Id == contactId) ?? throw IdentityErrors.NotFound("contact");
        if (!contact.IsVerified) throw new BusinessRuleException("identity.contact_unverified", "Verify this contact before making it primary.");
        MarkPrimary(all, contact);
        (await lookup.RequireAsync(userId, cancellationToken)).UsePrimaryContact(contact.ContactType, contact.NormalizedValue);
    }

    private static void MarkPrimary(IReadOnlyList<UserContact> all, UserContact primary)
    {
        foreach (var other in all.Where(item => item.ContactType == primary.ContactType))
        {
            other.SetPrimary(other.Id == primary.Id);
        }
    }

    public async Task RemoveAsync(Guid userId, Guid contactId, CancellationToken cancellationToken)
    {
        var all = await contacts.ListByUserAsync(userId, cancellationToken);
        var contact = all.FirstOrDefault(item => item.Id == contactId) ?? throw IdentityErrors.NotFound("contact");
        if (!all.Any(item => item.Id != contactId && item.IsVerified && item.IsLoginEnabled)) throw new BusinessRuleException("identity.last_contact", "Keep at least one other verified contact so you can still sign in and recover your account.");
        contact.Deactivate();
    }
}
