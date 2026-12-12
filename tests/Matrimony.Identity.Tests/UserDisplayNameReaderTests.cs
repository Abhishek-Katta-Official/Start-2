using Matrimony.Identity.BusinessLogicServices.Services;
using Matrimony.Identity.Domain.Entities;

namespace Matrimony.Identity.Tests;

public sealed class UserDisplayNameReaderTests
{
    [Fact]
    public async Task ReturnsOnlyAccountsWithADisplayName()
    {
        var (asha, ravi, unnamed) = (Named("Asha"), Named("Ravi"), UserAccount.Register("+919800000010"));
        var reader = new UserDisplayNameReader(new InMemoryUserAccountRepository(asha, ravi, unnamed));

        var names = await reader.ListDisplayNamesAsync([asha.Id, ravi.Id, unnamed.Id], CancellationToken.None);

        Assert.Equal(new Dictionary<Guid, string> { [asha.Id] = "Asha", [ravi.Id] = "Ravi" }, names);
    }

    [Fact]
    public async Task IgnoresUnknownAndBlankNames()
    {
        var blank = UserAccount.RegisterPending("  ", null, null);
        var reader = new UserDisplayNameReader(new InMemoryUserAccountRepository(blank));

        var names = await reader.ListDisplayNamesAsync([blank.Id, Guid.NewGuid()], CancellationToken.None);

        Assert.Empty(names);
    }

    [Fact]
    public async Task AnEmptyRequestDoesNotQuery()
    {
        var repository = new InMemoryUserAccountRepository(Named("Asha"));

        var names = await new UserDisplayNameReader(repository).ListDisplayNamesAsync([], CancellationToken.None);

        Assert.Empty(names);
        Assert.Null(repository.LastRequestedIds);
    }

    private static UserAccount Named(string displayName) => UserAccount.RegisterPending(displayName, null, null);
}
