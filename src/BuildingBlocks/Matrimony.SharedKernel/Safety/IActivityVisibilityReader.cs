namespace Matrimony.SharedKernel.Safety;

public interface IActivityVisibilityReader
{
    Task<IReadOnlyDictionary<Guid, ActivityAudience>> ListAudiencesAsync(IReadOnlyCollection<Guid> subjectUserIds, CancellationToken cancellationToken);
}
