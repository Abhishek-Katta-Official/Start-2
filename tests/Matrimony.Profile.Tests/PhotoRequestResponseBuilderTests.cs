using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class PhotoRequestResponseBuilderTests
{
    private static readonly Guid Visible = Guid.Parse("00000000-0000-0000-0000-0000000000f1");

    private static readonly Guid Withheld = Guid.Parse("00000000-0000-0000-0000-0000000000f2");

    private static PhotoAccessRequest IncomingFrom(Guid requesterUserId) => PhotoAccessRequest.Create(PublishedProfile(), requesterUserId, requesterUserId, Now);

    private static PhotoRequestResponseBuilder CreateBuilder(FakeMemberProfileRepository profiles, ProfileViewTestServices services) =>
        new(profiles, services.CreateResolver(), new ProfileClock(new FixedTimeProvider(Now)));

    [Fact]
    public async Task InboxLoadsEveryCounterpartInOneQueryAndHidesWithheldOnes()
    {
        var profiles = new FakeMemberProfileRepository(PublishedProfile(Visible), PublishedProfile(Withheld));
        var services = new ProfileViewTestServices { Privacy = new FakePrivacyPolicyDecider { Withheld = [Withheld] } };
        var responses = await CreateBuilder(profiles, services).BuildAllAsync([IncomingFrom(Visible), IncomingFrom(Withheld), IncomingFrom(Visible)], PhotoRequestDirection.Incoming, Owner, CancellationToken.None);
        Assert.Equal([true, false, true], responses.Select(response => response.Counterpart is not null).ToList());
        Assert.Equal((1, 0, 1), (profiles.ListByOwnersCalls, profiles.FindByOwnerCalls, services.Privacy.WithheldCalls));
    }

    [Fact]
    public async Task EmptyInboxRunsNoQuery()
    {
        var profiles = new FakeMemberProfileRepository();
        var services = new ProfileViewTestServices();
        Assert.Empty(await CreateBuilder(profiles, services).BuildAllAsync([], PhotoRequestDirection.Incoming, Owner, CancellationToken.None));
        Assert.Equal((0, 0), (profiles.ListByOwnersCalls, services.Privacy.WithheldCalls));
    }
}
