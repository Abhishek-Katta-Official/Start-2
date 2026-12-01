using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberAccount : AuditableEntity, IChangeTracked
{
    private MemberAccount()
    {
    }

    public Guid UserId { get; private set; }

    Guid IChangeTracked.HistorySubjectUserId => UserId;

    public ProfileFor ProfileFor { get; private set; }

    public ProfileCreationMode CreationMode { get; private set; }

    public MatchmakingPath MatchmakingPath { get; private set; }

    public Guid? BranchId { get; private set; }

    public Guid? MatchmakerId { get; private set; }

    public MemberAccountStatus Status { get; private set; }

    public static MemberAccount Start(Guid userId, ProfileFor profileFor) => new()
    {
        UserId = userId,
        ProfileFor = profileFor,
        CreationMode = ResolveCreationMode(profileFor),
        MatchmakingPath = MatchmakingPath.NotChosen,
        Status = MemberAccountStatus.Active
    };

    public void ChangeProfileFor(ProfileFor profileFor)
    {
        ProfileFor = profileFor;
        CreationMode = ResolveCreationMode(profileFor);
    }

    public void ChoosePath(MatchmakingPath path)
    {
        if (path == MatchmakingPath.NotChosen)
        {
            throw new BusinessRuleException("member.path_required", "Choose Self-service or Assisted.");
        }

        MatchmakingPath = path;
        if (path == MatchmakingPath.SelfService)
        {
            BranchId = null;
            MatchmakerId = null;
        }
    }

    public void AssignBureau(Guid branchId, Guid matchmakerId)
    {
        MatchmakingPath = MatchmakingPath.Assisted;
        BranchId = branchId;
        MatchmakerId = matchmakerId;
    }

    public void ChangeStatus(MemberAccountStatus status) => Status = status;

    private static ProfileCreationMode ResolveCreationMode(ProfileFor profileFor) => profileFor switch
    {
        ProfileFor.Myself => ProfileCreationMode.Self,
        ProfileFor.Client => ProfileCreationMode.Matchmaker,
        _ => ProfileCreationMode.Family
    };
}
