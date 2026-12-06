namespace Matrimony.SharedKernel.Safety;

public interface ISafetyReportSubmitter
{
    Task<Guid> SubmitAsync(SafetyReportCommand command, CancellationToken cancellationToken);
}
