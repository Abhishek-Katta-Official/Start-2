using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;

namespace Matrimony.PrivacySafety.Tests.Fakes;

public sealed class FakeConsentCatalogueRepository(IReadOnlyList<ConsentPurpose> purposes) : IConsentCatalogueRepository
{
    public Task<IReadOnlyList<ConsentPurpose>> ListPurposesAsync(CancellationToken cancellationToken) => Task.FromResult(purposes);

    public Task<ConsentPurpose?> FindPurposeAsync(string purposeCode, CancellationToken cancellationToken) =>
        Task.FromResult(purposes.FirstOrDefault(purpose => purpose.Code == purposeCode));

    public Task<IReadOnlyList<ConsentText>> ListTextsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ConsentText>>([]);

    public void AddText(ConsentText text)
    {
    }
}
