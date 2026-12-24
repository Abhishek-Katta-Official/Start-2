namespace Matrimony.SharedKernel.Branches;

public sealed class MemberBranchMoveBusyException(Exception conflict)
    : Exception("The member changed at the same moment. The move is tried again later.", conflict);
