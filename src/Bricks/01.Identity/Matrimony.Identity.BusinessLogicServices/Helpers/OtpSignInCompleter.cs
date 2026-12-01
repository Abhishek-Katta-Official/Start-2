using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class OtpSignInCompleter(UserAccountRegistrar registrar, LoginAttemptRecorder recorder, SessionIssuer sessionIssuer, TimeProvider timeProvider)
{
    public async Task<SessionResponse> CompleteAsync(string phoneNumber, ClientDevice device, CancellationToken cancellationToken)
    {
        var (user, isNewUser) = await registrar.FindOrRegisterByPhoneAsync(phoneNumber, cancellationToken);
        if (!user.CanSignInNow(timeProvider.GetUtcNow())) throw await recorder.RecordFailureAsync(user, phoneNumber, "PhoneOtp", "AccountNotEligible", device, cancellationToken);
        user.MarkContactVerified(Domain.Enums.ContactType.Phone, phoneNumber);
        recorder.RecordSuccess(user, phoneNumber, "PhoneOtp", device);
        return await sessionIssuer.IssueAsync(user, device, isNewUser, cancellationToken);
    }
}
