using Matrimony.Identity.BusinessLogicServices.Helpers;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;

namespace Matrimony.Identity.Tests;

public sealed class SessionTokenTests
{
    private static readonly SessionDevice Device = new("Test", DeviceType.Web, "127.0.0.1", "test");

    [Fact]
    public void RotatedTokensCanNotBeUsedAgainAndAreReportedAsReused()
    {
        var now = DateTimeOffset.UtcNow;
        var (first, second) = IssuePair(now);
        first.RotateTo(second, now, null);

        Assert.False(first.IsUsable(now));
        Assert.True(first.IsReused);
        Assert.True(second.IsUsable(now));
    }

    private static (RefreshToken First, RefreshToken Second) IssuePair(DateTimeOffset now)
    {
        var session = UserSession.Start(Guid.NewGuid(), Device, now, TimeSpan.FromDays(30));
        return (RefreshToken.Issue(session, RefreshTokenHashing.Hash("first"), session.ExpiresOn, null), RefreshToken.Issue(session, RefreshTokenHashing.Hash("second"), session.ExpiresOn, null));
    }

    [Fact]
    public void RevokedAndExpiredSessionsAreInactive()
    {
        var now = DateTimeOffset.UtcNow;
        var session = UserSession.Start(Guid.NewGuid(), Device, now, TimeSpan.FromDays(1));

        Assert.False(session.IsActive(now.AddDays(2)));
        session.Revoke(now, "Signed out");
        Assert.False(session.IsActive(now));
    }

    [Fact]
    public void StoresOnlyAHashOfTheRefreshToken()
    {
        var token = RefreshTokenHashing.CreateToken();

        Assert.NotEqual(token, RefreshTokenHashing.Hash(token));
        Assert.Equal(64, RefreshTokenHashing.Hash(token).Length);
    }
}
