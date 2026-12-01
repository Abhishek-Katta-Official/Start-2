using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Interfaces;

public interface IPasswordAuthenticationService
{
    Task<SessionResponse> SignInAsync(PasswordLoginRequest request, ClientDevice device, CancellationToken cancellationToken);

    Task<AcceptedResponse> ForgotAsync(ForgotPasswordRequest request, CancellationToken cancellationToken);

    Task<AcceptedResponse> ResetAsync(ResetPasswordRequest request, CancellationToken cancellationToken);

    Task<AcceptedResponse> ChangeAsync(Guid userId, Guid? sessionId, ChangePasswordRequest request, CancellationToken cancellationToken);
}
