using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class ConsentCatalogueRepository(PrivacySafetyDbContext context) : IConsentCatalogueRepository
{
    public async Task<IReadOnlyList<ConsentPurpose>> ListPurposesAsync(CancellationToken cancellationToken) =>
        await context.ConsentPurposes.AsNoTracking().OrderBy(purpose => purpose.DisplayOrder).ToListAsync(cancellationToken);

    public Task<ConsentPurpose?> FindPurposeAsync(string purposeCode, CancellationToken cancellationToken) =>
        context.ConsentPurposes.FirstOrDefaultAsync(purpose => purpose.Code == purposeCode, cancellationToken);

    public async Task<IReadOnlyList<ConsentText>> ListTextsAsync(CancellationToken cancellationToken) =>
        await context.ConsentTexts.AsNoTracking().ToListAsync(cancellationToken);

    public void AddText(ConsentText text) => context.ConsentTexts.Add(text);
}
