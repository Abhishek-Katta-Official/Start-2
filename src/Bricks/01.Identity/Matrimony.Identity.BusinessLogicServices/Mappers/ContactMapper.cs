using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Values;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class ContactMapper
{
    public static ContactResponse MapToResponse(this UserContact contact, bool isMasked) =>
        new(contact.Id, contact.ContactType.ToString(), isMasked ? DestinationMasker.Mask(new NormalizedContact(contact.ContactType, contact.NormalizedValue)) : contact.NormalizedValue,
            contact.IsPrimary, contact.IsVerified, contact.VerifiedOn, contact.IsLoginEnabled);

    public static IReadOnlyList<ContactResponse> MapToResponses(this IEnumerable<UserContact> contacts, bool isMasked) =>
        contacts.Select(contact => contact.MapToResponse(isMasked)).ToList();
}
