using System.Text.Json;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Shortlists;

namespace Matrimony.Matchmaker.Tests;

public sealed class ActivityTests
{
    private readonly MatchmakerOffice office = new();

    [Theory]
    [InlineData(InterestEventTypes.InterestCreated, true, MatchmakerActivityActions.InterestSent)]
    [InlineData(InterestEventTypes.InterestWithdrawn, true, MatchmakerActivityActions.InterestWithdrawn)]
    [InlineData(InterestEventTypes.InterestReminderDue, true, MatchmakerActivityActions.InterestReminded)]
    [InlineData(InterestEventTypes.InterestInformationResponded, true, MatchmakerActivityActions.InformationSent)]
    [InlineData(InterestEventTypes.InterestAccepted, false, MatchmakerActivityActions.InterestAccepted)]
    [InlineData(InterestEventTypes.InterestDeclined, false, MatchmakerActivityActions.InterestDeclined)]
    [InlineData(InterestEventTypes.InterestInformationRequested, false, MatchmakerActivityActions.InformationRequested)]
    [InlineData(InterestEventTypes.InterestConnectionClosed, false, MatchmakerActivityActions.ConnectionClosed)]
    public async Task Interest_actions_are_recorded_for_the_represented_member(string eventType, bool isSender, string action)
    {
        await office.ChooseAsync(office.Lakshmi);
        await ReportAsync(eventType, isSender, office.Lakshmi.UserId);
        var recorded = office.Store.Activities.Single(activity => activity.SourceEventId is not null);
        Assert.Equal((action, (Guid?)office.Member, (Guid?)office.Candidate), (recorded.Action, recorded.MemberUserId, recorded.TargetUserId));
    }

    [Theory]
    [InlineData(InterestEventTypes.InterestAccepted, true)]
    [InlineData(InterestEventTypes.InterestCreated, false)]
    [InlineData(InterestEventTypes.InterestExpired, true)]
    [InlineData(InterestEventTypes.MutualInterestEstablished, true)]
    public async Task Actions_of_the_other_side_and_of_the_system_are_ignored(string eventType, bool isSender)
    {
        await office.ChooseAsync(office.Lakshmi);
        await ReportAsync(eventType, isSender, office.Lakshmi.UserId);
        Assert.DoesNotContain(office.Store.Activities, activity => activity.SourceEventId is not null);
    }

    [Fact]
    public async Task Closing_a_connection_is_recorded_only_for_the_represented_member()
    {
        office.PlaceMember(office.Candidate);
        await office.ChooseAsync(office.Lakshmi);
        await office.ChooseAsync(office.Lakshmi, office.Candidate);
        await ReportAsync(InterestEventTypes.InterestConnectionClosed, false, office.Lakshmi.UserId);
        Assert.Equal(office.Member, office.Store.Activities.Single(activity => activity.SourceEventId is not null).MemberUserId);
    }

    [Fact]
    public async Task Actions_of_the_member_or_of_unassigned_staff_are_ignored()
    {
        await office.ChooseAsync(office.Lakshmi);
        foreach (var actor in new Guid?[] { office.Member, office.Kiran.UserId, null }) await ReportAsync(InterestEventTypes.InterestCreated, true, actor);
        Assert.DoesNotContain(office.Store.Activities, activity => activity.SourceEventId is not null);
    }

    [Fact]
    public async Task The_same_event_is_recorded_once()
    {
        await office.ChooseAsync(office.Lakshmi);
        var added = new ShortlistEventEnvelope(Guid.NewGuid(), ShortlistEventTypes.CandidateAddedToShortlist, office.Member, Guid.NewGuid(), null, office.Candidate, office.Lakshmi.UserId, "{}", office.Time.Now);
        await office.Get<IShortlistEventSubscriber>().HandleAsync(added, CancellationToken.None);
        await office.Get<IShortlistEventSubscriber>().HandleAsync(added, CancellationToken.None);
        Assert.Single(office.Store.Activities, activity => activity.Action == MatchmakerActivityActions.ShortlistAdded);
    }

    [Fact]
    public async Task The_members_own_shortlist_changes_are_not_recorded()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.Get<IShortlistEventSubscriber>().HandleAsync(new ShortlistEventEnvelope(Guid.NewGuid(), ShortlistEventTypes.CandidateAddedToShortlist, office.Member, Guid.NewGuid(), null, office.Candidate, office.Member, "{}", office.Time.Now), CancellationToken.None);
        Assert.DoesNotContain(office.Store.Activities, activity => activity.SourceEventId is not null);
    }

    [Fact]
    public async Task The_member_reads_titles_and_names()
    {
        await office.ChooseAsync(office.Lakshmi);
        await ReportAsync(InterestEventTypes.InterestCreated, true, office.Lakshmi.UserId);
        var latest = (await office.Service.OpenAsync(office.Self, CancellationToken.None)).Activity[0];
        Assert.Equal(("Interest sent", office.Lakshmi.UserId.ToString("N"), "Ravi K."), (latest.Title, latest.ActorName, latest.TargetName));
    }

    [Fact]
    public void Every_action_has_a_readable_title() =>
        Assert.All(MatchmakerActivityActions.All, action => Assert.NotEqual(action, MatchmakerActivityActions.DescribeTitle(action)));

    private Task ReportAsync(string eventType, bool isSender, Guid? actorUserId)
    {
        var (sender, receiver) = isSender ? (office.Member, office.Candidate) : (office.Candidate, office.Member);
        return office.Get<IInterestEventSubscriber>().HandleAsync(new InterestEventEnvelope(Guid.NewGuid(), eventType, Guid.NewGuid(), null, sender, receiver, JsonSerializer.Serialize(new { ActorUserId = actorUserId, MemberUserId = office.Member }), office.Time.Now), CancellationToken.None);
    }
}
