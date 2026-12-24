using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class AssignmentRepairer(IAssistedMemberSource source, IAssistedMemberCorrector corrector, IMatchmakerAssignmentRepository assignments, IMatchmakerOutboxRepository outbox, AssignmentWriter writer, TimeProvider timeProvider, ILogger<AssignmentRepairer> logger)
{
    public const string JobName = "matchmaker.repair-assignments";

    private static readonly MatchmakerScopeFilter Everywhere = new(true, [], []);

    public static Task RunDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<AssignmentRepairer>().RunAsync(cancellationToken);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var members = await source.ListAsync(cancellationToken);
        var active = (await assignments.ListActiveInScopeAsync(Everywhere, cancellationToken)).ToDictionary(assignment => assignment.MemberUserId);
        await FinishAllAsync(members, active, cancellationToken);
        await EndAllAsync(members, active, cancellationToken);
    }

    private async Task FinishAllAsync(IReadOnlyList<AssistedMember> members, IReadOnlyDictionary<Guid, MatchmakerAssignment> active, CancellationToken cancellationToken)
    {
        var undelivered = await outbox.ListUndeliveredMembersAsync(cancellationToken);
        foreach (var member in FindUnfinished(members, active)) await TryAsync(() => FinishAsync(member, active.GetValueOrDefault(member.MemberUserId), undelivered, cancellationToken));
    }

    private async Task EndAllAsync(IReadOnlyList<AssistedMember> members, IReadOnlyDictionary<Guid, MatchmakerAssignment> active, CancellationToken cancellationToken)
    {
        var undelivered = await outbox.ListUndeliveredMembersAsync(cancellationToken);
        foreach (var assignment in FindAbandoned(members, active)) await TryAsync(() => EndAsync(assignment, undelivered, cancellationToken));
    }

    private async Task TryAsync(Func<Task> repair)
    {
        try
        {
            await repair();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "One assignment could not be repaired now and will be tried again.");
        }
    }

    private List<AssistedMember> FindUnfinished(IReadOnlyList<AssistedMember> members, IReadOnlyDictionary<Guid, MatchmakerAssignment> active)
    {
        var now = timeProvider.GetUtcNow();
        return members.Where(member => AssignmentRepairRules.IsUnfinished(member.MatchmakerId, member.ChangedOn, active.GetValueOrDefault(member.MemberUserId), now)).ToList();
    }

    private List<MatchmakerAssignment> FindAbandoned(IReadOnlyList<AssistedMember> members, IReadOnlyDictionary<Guid, MatchmakerAssignment> active)
    {
        var assisted = members.Select(member => member.MemberUserId).ToHashSet();
        var now = timeProvider.GetUtcNow();
        return active.Values.Where(assignment => !assisted.Contains(assignment.MemberUserId) && AssignmentRepairRules.IsSettled(assignment.AssignedOn, now)).ToList();
    }

    private async Task FinishAsync(AssistedMember member, MatchmakerAssignment? current, IReadOnlyDictionary<Guid, bool> undelivered, CancellationToken cancellationToken)
    {
        var isUndelivered = undelivered.TryGetValue(member.MemberUserId, out var isStillTried);
        if (isStillTried) return;
        if (isUndelivered || !await TryAssignAsync(member, cancellationToken)) await corrector.CorrectAsync(member.MemberUserId, current?.MatchmakerId, cancellationToken);
    }

    private async Task<bool> TryAssignAsync(AssistedMember member, CancellationToken cancellationToken)
    {
        try
        {
            await writer.AssignAsync(member.MapToRepairOrder(), cancellationToken);
            return true;
        }
        catch (BusinessRuleException refusal) when (refusal.Code != MatchmakerErrors.ConflictCode)
        {
            return false;
        }
    }

    private async Task EndAsync(MatchmakerAssignment assignment, IReadOnlyDictionary<Guid, bool> undelivered, CancellationToken cancellationToken)
    {
        var isUndelivered = undelivered.TryGetValue(assignment.MemberUserId, out var isStillTried);
        if (isStillTried) return;
        await (isUndelivered
            ? corrector.CorrectAsync(assignment.MemberUserId, assignment.MatchmakerId, cancellationToken)
            : writer.ReleaseAsync(assignment.MemberUserId, null, AssignmentReasons.LeftByMember, cancellationToken));
    }
}
