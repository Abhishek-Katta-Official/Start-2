using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Repositories;

public interface IDataSubjectRequestRepository
{
    void Add(DataSubjectRequest request);

    Task<DataSubjectRequest?> FindAsync(Guid requestId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DataSubjectRequest>> ListBySubjectAsync(Guid subjectUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DataSubjectRequest>> ListOpenAsync(int take, CancellationToken cancellationToken);

    Task<bool> HasOpenAsync(Guid subjectUserId, DataSubjectRequestType requestType, CancellationToken cancellationToken);
}
