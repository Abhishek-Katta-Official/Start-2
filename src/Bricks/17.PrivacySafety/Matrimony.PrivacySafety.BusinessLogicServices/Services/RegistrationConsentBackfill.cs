using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel.Activity;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Search;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class RegistrationConsentBackfill(
    RegistrationConsentImporter importer,
    IConsentRecordRepository records,
    IMemberConsentReader memberConsents,
    ISearchCandidateSource profileOwners,
    IMemberActivityReader activeMembers,
    PrivacySafetyCommitter committer,
    TimeProvider timeProvider)
{
    public const string JobName = "privacy-safety.registration-consent-backfill";

    public const int BatchSize = 100;

    public static Task RunOnceAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<RegistrationConsentBackfill>().RunAsync(cancellationToken);

    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var known = (await profileOwners.ListOwnerUserIdsAsync(cancellationToken)).Concat(await activeMembers.ListActiveSinceAsync(DateTimeOffset.MinValue, cancellationToken));
        var imported = await records.ListSubjectsWithEvidenceAsync(RegistrationConsentRules.ImportEvidence, cancellationToken);
        var pending = known.Distinct().Except(imported).ToList();
        foreach (var batch in pending.Chunk(BatchSize)) await ImportBatchAsync(batch, cancellationToken);
        return pending.Count;
    }

    private async Task ImportBatchAsync(IEnumerable<Guid> subjectUserIds, CancellationToken cancellationToken)
    {
        foreach (var subjectUserId in subjectUserIds) await ImportSubjectAsync(subjectUserId, cancellationToken);
        await committer.CommitAsync(cancellationToken);
    }

    private async Task ImportSubjectAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        await importer.ImportAsync((await memberConsents.ListActiveConsentsAsync(subjectUserId, cancellationToken)).MapToBackfillImport(subjectUserId, timeProvider.GetUtcNow()), cancellationToken);
}
