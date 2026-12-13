using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Members;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class RegistrationConsentImportRunner(RegistrationConsentImporter importer, PrivacySafetyCommitter committer)
{
    public const string JobName = "privacy-safety.registration-consents";

    public static Task ImportFromEventAsync(IServiceProvider services, MemberEventEnvelope memberEvent, CancellationToken cancellationToken) =>
        services.GetRequiredService<RegistrationConsentImportRunner>().ImportAsync(memberEvent, cancellationToken);

    public async Task<int> ImportAsync(MemberEventEnvelope memberEvent, CancellationToken cancellationToken)
    {
        if (RegistrationConsentPayloadReader.Read(memberEvent) is not { } import) return 0;
        var imported = await importer.ImportAsync(import, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return imported;
    }
}
