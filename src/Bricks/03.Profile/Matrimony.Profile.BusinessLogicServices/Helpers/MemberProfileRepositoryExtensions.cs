using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class MemberProfileRepositoryExtensions
{
    public static async Task<MemberProfile> FindOrCreateAsync(this IMemberProfileRepository repository, Guid ownerUserId, CancellationToken cancellationToken) =>
        await repository.FindByOwnerAsync(ownerUserId, cancellationToken) ?? repository.Add(MemberProfile.Create(ownerUserId));

    public static async Task<MemberProfile> RequireAsync(this IMemberProfileRepository repository, Guid profileId, CancellationToken cancellationToken) =>
        await repository.FindAsync(profileId, cancellationToken) ?? throw new BusinessRuleException("profile.not_found", "Profile not found.");

    public static async Task<MemberProfile> RequireByOwnerAsync(this IMemberProfileRepository repository, Guid ownerUserId, CancellationToken cancellationToken) =>
        await repository.FindByOwnerAsync(ownerUserId, cancellationToken) ?? throw new BusinessRuleException("profile.not_found", "Fill in your profile before submitting.");

    public static async Task<MemberProfile> SaveAsync(this IMemberProfileRepository repository, MemberProfile profile, CancellationToken cancellationToken)
    {
        await repository.SaveChangesAsync(cancellationToken);
        return profile;
    }
}
