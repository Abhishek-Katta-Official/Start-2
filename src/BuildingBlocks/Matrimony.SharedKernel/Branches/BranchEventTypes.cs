namespace Matrimony.SharedKernel.Branches;

public static class BranchEventTypes
{
    public const string BranchCreated = "BranchCreated";
    public const string BranchActivated = "BranchActivated";
    public const string BranchSuspended = "BranchSuspended";
    public const string BranchClosed = "BranchClosed";
    public const string TransferRequested = "BranchTransferRequested";
    public const string TransferCompleted = "BranchTransferCompleted";
    public const string TransferEnded = "BranchTransferEnded";
}
