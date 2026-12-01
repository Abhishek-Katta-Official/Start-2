using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class SessionMapper
{
    public static SessionResponse MapToSession(this UserAccount user, AccessToken token, Guid sessionId, IssuedRefreshToken refresh, bool isNewUser, bool hasPassword) =>
        new(token.Token, token.ExpiresOn, user.MapToCurrentUser(hasPassword), isNewUser, sessionId, refresh.Token, refresh.ExpiresOn);

    public static OtpChallengeResponse MapToResponse(this OtpChallenge challenge, string? developmentCode) =>
        new(challenge.Id, challenge.PhoneNumber, challenge.ExpiresOn, developmentCode);

    public static SessionInfoResponse MapToInfo(this UserSession session, Guid? currentSessionId, DateTimeOffset now) =>
        new(session.Id, session.DeviceName, session.DeviceType.ToString(), session.IpAddress, session.UserAgent, session.StartedOn, session.LastActivityOn, session.ExpiresOn, session.RevokedOn,
            session.RevokedOn is not null ? "Revoked" : session.IsActive(now) ? "Active" : "Expired", session.Id == currentSessionId);

    public static IReadOnlyList<SessionInfoResponse> MapToInfos(this IEnumerable<UserSession> sessions, Guid? currentSessionId, DateTimeOffset now) =>
        sessions.Select(session => session.MapToInfo(currentSessionId, now)).ToList();
}
