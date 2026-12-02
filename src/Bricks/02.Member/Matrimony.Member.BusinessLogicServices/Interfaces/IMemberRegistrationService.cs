using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberRegistrationService
{
    Task<MemberDetailsResponse> RegisterAsync(Guid actorUserId, RegisterMemberRequest request, CancellationToken cancellationToken);

    Task<DuplicateCheckResponse> CheckDuplicatesAsync(Guid actorUserId, DuplicateCheckRequest request, CancellationToken cancellationToken);

    Task<MemberRegistrationResponse> FindRegistrationAsync(Guid actorUserId, Guid registrationId, CancellationToken cancellationToken);

    Task<MemberRegistrationResponse?> FindMemberRegistrationAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);
}
