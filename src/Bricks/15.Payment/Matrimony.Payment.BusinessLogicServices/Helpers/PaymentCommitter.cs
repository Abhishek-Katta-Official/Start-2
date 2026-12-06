using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Payment.BusinessLogicServices.Services;
using Matrimony.Payment.Domain.Repositories;

namespace Matrimony.Payment.BusinessLogicServices.Helpers;

public sealed class PaymentCommitter(IPaymentUnitOfWork unitOfWork, IBackgroundJobScheduler scheduler)
{
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (await unitOfWork.SaveChangesAsync(cancellationToken) > 0) await scheduler.EnqueueAsync(PaymentOutboxDispatcher.JobName, PaymentOutboxDispatcher.DispatchPendingAsync, cancellationToken);
    }
}
