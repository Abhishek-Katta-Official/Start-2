using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Queries;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class MemberProfileRepository(ProfileDbContext context) : IMemberProfileRepository
{
    public void Add(MemberProfile entity) => context.MemberProfiles.Add(entity);

    public Task<MemberProfile?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberProfiles.FirstOrDefaultAsync(profile => profile.Id == id, cancellationToken);

    public Task<MemberProfile?> FindByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        context.MemberProfiles.FirstOrDefaultAsync(profile => profile.OwnerUserId == ownerUserId, cancellationToken);

    public async Task<IReadOnlyList<MemberProfile>> ListAsync(CancellationToken cancellationToken) =>
        await context.MemberProfiles.AsNoTracking().OrderBy(profile => profile.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberProfile>> ListByStatusAsync(MemberProfileStatus status, CancellationToken cancellationToken) =>
        await context.MemberProfiles
            .AsNoTracking()
            .Where(profile => profile.Status == status)
            .OrderBy(profile => profile.SubmittedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberProfile>> SearchAsync(ProfileSearchCriteria criteria, CancellationToken cancellationToken)
    {
        var query = context.MemberProfiles.AsNoTracking().Where(profile => criteria.Statuses.Contains(profile.Status));

        if (criteria.ExcludedOwnerUserId is { } excluded)
        {
            query = query.Where(profile => profile.OwnerUserId != excluded);
        }
        if (criteria.Gender is { } gender)
        {
            query = query.Where(profile => profile.Gender == gender);
        }
        if (criteria.BornOnOrAfter is { } earliest)
        {
            query = query.Where(profile => profile.DateOfBirth >= earliest);
        }
        if (criteria.BornOnOrBefore is { } latest)
        {
            query = query.Where(profile => profile.DateOfBirth <= latest);
        }
        if (criteria.MinHeightCm is { } minHeight)
        {
            query = query.Where(profile => profile.HeightCm >= minHeight);
        }
        if (criteria.MaxHeightCm is { } maxHeight)
        {
            query = query.Where(profile => profile.HeightCm <= maxHeight);
        }
        if (criteria.Religions.Count > 0)
        {
            query = query.Where(profile => criteria.Religions.Contains(profile.Religion!));
        }
        if (criteria.MotherTongues.Count > 0)
        {
            query = query.Where(profile => criteria.MotherTongues.Contains(profile.MotherTongue!));
        }
        if (criteria.Cities.Count > 0)
        {
            query = query.Where(profile => criteria.Cities.Contains(profile.City!));
        }
        if (criteria.Educations.Count > 0)
        {
            query = query.Where(profile => criteria.Educations.Contains(profile.HighestEducation!));
        }
        if (criteria.MaritalStatuses.Count > 0)
        {
            query = query.Where(profile => profile.MaritalStatus.HasValue && criteria.MaritalStatuses.Contains(profile.MaritalStatus.Value));
        }

        return await query
            .OrderByDescending(profile => profile.ReviewedOn)
            .Take(criteria.Limit)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
