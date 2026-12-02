using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberUserRepository(MemberDbContext context) : IMemberUserRepository
{
    public MemberUser Add(MemberUser entity) => context.MemberUsers.Add(entity).Entity;

    public Task<MemberUser?> FindAsync(Guid memberId, Guid linkId, CancellationToken cancellationToken) =>
        context.MemberUsers.FirstOrDefaultAsync(link => link.MemberId == memberId && link.Id == linkId, cancellationToken);

    public Task<MemberUser?> FindPendingByInvitationAsync(string invitationCodeHash, CancellationToken cancellationToken) =>
        context.MemberUsers.FirstOrDefaultAsync(link => link.InvitationCodeHash == invitationCodeHash && link.Status == MemberUserStatus.Pending, cancellationToken);

    public async Task<IReadOnlyList<MemberUser>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberUsers.Where(link => link.MemberId == memberId).OrderByDescending(link => link.IsPrimary).ThenBy(link => link.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberUser>> ListActiveByUserAsync(Guid identityUserId, CancellationToken cancellationToken) =>
        await context.MemberUsers.Where(link => link.IdentityUserId == identityUserId && link.Status == MemberUserStatus.Active).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberUser>> ListPrimaryByMembersAsync(IReadOnlyCollection<Guid> memberIds, CancellationToken cancellationToken) =>
        await context.MemberUsers.AsNoTracking().Where(link => memberIds.Contains(link.MemberId) && link.IsPrimary && link.Status == MemberUserStatus.Active).ToListAsync(cancellationToken);
}
