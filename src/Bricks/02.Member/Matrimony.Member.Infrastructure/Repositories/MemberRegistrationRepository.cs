using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberRegistrationRepository(MemberDbContext context) : IMemberRegistrationRepository
{
    public MemberRegistration Add(MemberRegistration entity) => context.MemberRegistrations.Add(entity).Entity;

    public MemberSource Add(MemberSource entity) => context.MemberSources.Add(entity).Entity;

    public Task<MemberRegistration?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberRegistrations.FirstOrDefaultAsync(registration => registration.Id == id, cancellationToken);

    public Task<MemberRegistration?> FindByMemberAsync(Guid memberId, CancellationToken cancellationToken) =>
        context.MemberRegistrations.FirstOrDefaultAsync(registration => registration.MemberId == memberId, cancellationToken);

    public Task<MemberRegistration?> FindByIdempotencyKeyAsync(Guid registeredByUserId, string idempotencyKey, CancellationToken cancellationToken) =>
        context.MemberRegistrations.FirstOrDefaultAsync(registration => registration.RegisteredByUserId == registeredByUserId && registration.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task<IReadOnlyList<MemberSource>> ListSourcesAsync(CancellationToken cancellationToken) =>
        await context.MemberSources.OrderBy(source => source.DisplayOrder).ThenBy(source => source.Name).ToListAsync(cancellationToken);

    public Task<MemberSource?> FindSourceAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberSources.FirstOrDefaultAsync(source => source.Id == id, cancellationToken);

    public Task<MemberSource?> FindSourceByCodeAsync(string code, CancellationToken cancellationToken) =>
        context.MemberSources.FirstOrDefaultAsync(source => source.Code == code.Trim().ToUpper(), cancellationToken);
}
