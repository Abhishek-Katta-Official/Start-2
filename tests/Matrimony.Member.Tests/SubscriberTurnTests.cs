using Matrimony.SharedKernel.Outbox;
using Xunit;

namespace Matrimony.Member.Tests;

public sealed class SubscriberTurnTests
{
    private readonly List<string> _steps = [];

    [Fact]
    public async Task HandleInTurn_StartsTheNextOnlyWhenTheLastIsDone()
    {
        await new[] { "first", "second" }.HandleInTurnAsync(HandleAsync);

        Assert.Equal(["first starts", "first ends", "second starts", "second ends"], _steps);
    }

    [Fact]
    public async Task HandleInTurn_ReachesEveryoneWhenOneFails()
    {
        var failure = await Assert.ThrowsAsync<AggregateException>(() => new[] { "broken", "second" }.HandleInTurnAsync(HandleOrBreakAsync));

        Assert.Contains("broken", failure.Message);
        Assert.Contains("second ends", _steps);
    }

    private Task HandleOrBreakAsync(string name) => name == "broken" ? throw new InvalidOperationException(name) : HandleAsync(name);

    private async Task HandleAsync(string name)
    {
        _steps.Add($"{name} starts");
        await Task.Delay(5);
        _steps.Add($"{name} ends");
    }
}
