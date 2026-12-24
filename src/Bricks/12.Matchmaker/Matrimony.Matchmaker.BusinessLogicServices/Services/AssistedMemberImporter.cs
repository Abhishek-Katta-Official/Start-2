using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class AssistedMemberImporter(IAssistedMemberSource source, IMatchmakerStaffRepository staff, IMatchmakerAssignmentRepository assignments, MatchmakerRecorder recorder, MatchmakerCommitter committer)
{
    public const string JobName = "matchmaker.import-assisted-members";

    public static Task ImportMissingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<AssistedMemberImporter>().RunAsync(cancellationToken);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var known = await assignments.ListEverAssignedMembersAsync(cancellationToken);
        foreach (var member in (await source.ListAsync(cancellationToken)).Where(member => !known.Contains(member.MemberUserId)))
            await committer.TryRunAsync(() => PrepareAsync(member, cancellationToken), cancellationToken);
    }

    private async Task PrepareAsync(AssistedMember member, CancellationToken cancellationToken)
    {
        if (await staff.FindInAnyTenantAsync(member.MatchmakerId, cancellationToken) is not { } matchmaker || matchmaker.UserId == member.MemberUserId) return;
        var assignment = assignments.Add(MatchmakerAssignment.Begin(matchmaker, new AssignmentStart(member.MemberUserId, null, AssignmentReasons.CarriedOver, recorder.Now)));
        recorder.Record(assignment, MatchmakerActivityActions.Assigned, null);
    }
}
