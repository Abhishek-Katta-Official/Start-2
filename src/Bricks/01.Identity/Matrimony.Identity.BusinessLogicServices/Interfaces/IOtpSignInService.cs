using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IOtpSignInService
{
    Task<OtpChallengeResponse> RequestAsync(RequestOtpRequest request, CancellationToken cancellationToken);

    Task<SessionResponse> VerifyAsync(VerifyOtpRequest request, ClientDevice device, CancellationToken cancellationToken);
}
