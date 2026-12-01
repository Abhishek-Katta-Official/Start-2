using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public static class InterestRepositoryExtensions
{
    public static async Task<InterestRequest> RequireAsync(this IInterestRequestRepository repository, Guid id, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken)
        ?? throw new BusinessRuleException("interest.not_found", "This interest no longer exists.");

    public static async Task<EngagementSettings> ReadCurrentAsync(this IEngagementSettingsRepository repository, CancellationToken cancellationToken) =>
        await repository.FindCurrentAsync(cancellationToken) ?? EngagementSettings.CreateDefault();
}
