namespace Matrimony.Tenant.Domain.Enums;

public enum ProvisioningStep
{
    OwnerInvitation,
    InitialRoles,
    ConfigurationTemplate,
    DefaultBranch,
    SubscriptionLink,
    ReadinessCheck,
    Finished
}
