using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class LoginAttempt : AuditableEntity
{
    private LoginAttempt()
    {
    }

    public Guid? UserId { get; private set; }

    public string Identifier { get; private set; } = string.Empty;

    public string Method { get; private set; } = string.Empty;

    public DateTimeOffset AttemptedOn { get; private set; }

    public bool IsSuccessful { get; private set; }

    public string? FailureReason { get; private set; }

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public static LoginAttempt Record(Guid? userId, string identifier, string method, bool isSuccessful, string? failureReason, SessionDevice device, DateTimeOffset now) => new()
    {
        UserId = userId,
        Identifier = identifier,
        Method = method,
        IsSuccessful = isSuccessful,
        FailureReason = failureReason,
        IpAddress = device.IpAddress,
        UserAgent = device.UserAgent,
        AttemptedOn = now
    };
}
