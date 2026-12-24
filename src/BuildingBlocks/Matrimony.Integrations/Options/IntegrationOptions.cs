namespace Matrimony.Integrations.Options;

public sealed class IntegrationOptions
{
    public const string SectionName = "Integrations";

    public string Payment { get; set; } = IntegrationProviders.Simulated;

    public string Notifications { get; set; } = IntegrationProviders.Log;

    public string FileStorage { get; set; } = IntegrationProviders.LocalDisk;

    public string LocalFileRoot { get; set; } = "App_Data/files";

    public string IdentityVerification { get; set; } = IntegrationProviders.ManualReview;

    public string MalwareScanning { get; set; } = IntegrationProviders.TestSignature;

    public string Cache { get; set; } = IntegrationProviders.Memory;

    public string BackgroundJobs { get; set; } = IntegrationProviders.InProcess;

    public string EventBus { get; set; } = IntegrationProviders.InProcess;

    public string Realtime { get; set; } = IntegrationProviders.SignalR;

    public string RealtimeBackplane { get; set; } = IntegrationProviders.None;
}
