using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IAccountService
{
    Task<CurrentUserResponse> UpdateAsync(Guid userId, UpdateMyAccountRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<ContactResponse>> ListContactsAsync(Guid userId, CancellationToken cancellationToken);

    Task<ChallengeResponse> AddContactAsync(Guid userId, AddContactRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<ContactResponse>> VerifyContactAsync(Guid userId, VerifyChallengeRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<ContactResponse>> MakePrimaryAsync(Guid userId, Guid contactId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ContactResponse>> RemoveContactAsync(Guid userId, Guid contactId, CancellationToken cancellationToken);

    Task<EffectivePermissionsResponse> ReadPermissionsAsync(Guid userId, CancellationToken cancellationToken);
}
