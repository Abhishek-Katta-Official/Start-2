using Matrimony.Identity.BusinessLogicServices.Options;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.Models.ValueObjects;
using Microsoft.Extensions.Options;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class SessionStarter(IUserSessionRepository sessions, IOptions<IdentityPolicyOptions> options)
{
    public (UserSession Session, IssuedRefreshToken Refresh) Start(UserAccount user, ClientDevice device, DateTimeOffset now)
    {
        var session = sessions.Add(UserSession.Start(user.Id, device.ToSessionDevice(), now, options.Value.SessionLifetime));
        user.RecordSignIn(now);
        return (session, IssueRefreshToken(session, now, device.IpAddress).Issued);
    }

    public (IssuedRefreshToken Issued, RefreshToken Stored) IssueRefreshToken(UserSession session, DateTimeOffset now, string? ipAddress)
    {
        var token = RefreshTokenHashing.CreateToken();
        var stored = sessions.Add(RefreshToken.Issue(session, RefreshTokenHashing.Hash(token), session.ExpiresOn, ipAddress));
        session.Touch(now);
        return (new IssuedRefreshToken(token, stored.ExpiresOn), stored);
    }
}
