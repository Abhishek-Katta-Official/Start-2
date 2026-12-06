using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IConsentCatalogueRepository
{
    Task<IReadOnlyList<ConsentPurpose>> ListPurposesAsync(CancellationToken cancellationToken);

    Task<ConsentPurpose?> FindPurposeAsync(string purposeCode, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConsentText>> ListTextsAsync(CancellationToken cancellationToken);

    void AddText(ConsentText text);
}
