using Matrimony.SharedKernel;

namespace Matrimony.DataLayer;

public sealed class SystemUserContext : IUserContext
{
    public string UserId => "system";
}
