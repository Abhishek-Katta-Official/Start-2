using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberTagRepository(MemberDbContext context) : IMemberTagRepository
{
    public MemberTag Add(MemberTag entity) => context.MemberTags.Add(entity).Entity;

    public MemberTagAssignment Add(MemberTagAssignment entity) => context.MemberTagAssignments.Add(entity).Entity;

    public async Task<IReadOnlyList<MemberTag>> ListTagsAsync(CancellationToken cancellationToken) =>
        await context.MemberTags.OrderBy(tag => tag.Category).ThenBy(tag => tag.Name).ToListAsync(cancellationToken);

    public Task<MemberTag?> FindTagAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberTags.FirstOrDefaultAsync(tag => tag.Id == id, cancellationToken);

    public Task<MemberTag?> FindTagByCodeAsync(string code, CancellationToken cancellationToken) =>
        context.MemberTags.FirstOrDefaultAsync(tag => tag.Code == code.Trim().ToUpper(), cancellationToken);

    public async Task<IReadOnlyList<MemberTagAssignment>> ListAssignmentsAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberTagAssignments.Where(assignment => assignment.MemberId == memberId).OrderByDescending(assignment => assignment.AssignedOn).ToListAsync(cancellationToken);
}
