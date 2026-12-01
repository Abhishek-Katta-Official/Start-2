using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class SessionMapper
{
    public static SessionResponse MapToSession(this UserAccount user, AccessToken token, bool isNewUser) =>
        new(token.Token, token.ExpiresOn, user.MapToCurrentUser(), isNewUser);

    public static OtpChallengeResponse MapToResponse(this OtpChallenge challenge, string? developmentCode) =>
        new(challenge.Id, challenge.PhoneNumber, challenge.ExpiresOn, developmentCode);
}
