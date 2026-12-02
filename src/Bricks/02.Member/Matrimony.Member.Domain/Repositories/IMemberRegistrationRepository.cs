using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Domain.Repositories;

public interface IMemberRegistrationRepository
{
    MemberRegistration Add(MemberRegistration entity);

    MemberSource Add(MemberSource entity);

    Task<MemberRegistration?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<MemberRegistration?> FindByMemberAsync(Guid memberId, CancellationToken cancellationToken);

    Task<MemberRegistration?> FindByIdempotencyKeyAsync(Guid registeredByUserId, string idempotencyKey, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberSource>> ListSourcesAsync(CancellationToken cancellationToken);

    Task<MemberSource?> FindSourceAsync(Guid id, CancellationToken cancellationToken);

    Task<MemberSource?> FindSourceByCodeAsync(string code, CancellationToken cancellationToken);
}
