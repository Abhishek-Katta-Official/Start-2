using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IRegistrationService
{
    Task<ChallengeResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);

    Task<SessionResponse> VerifyAsync(VerifyChallengeRequest request, ClientDevice device, CancellationToken cancellationToken);

    Task<ChallengeResponse> ResendAsync(ResendChallengeRequest request, CancellationToken cancellationToken);
}
