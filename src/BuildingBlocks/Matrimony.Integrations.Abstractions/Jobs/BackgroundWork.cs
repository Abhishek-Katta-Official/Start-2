namespace Matrimony.Integrations.Abstractions.Jobs;

public delegate Task BackgroundWork(IServiceProvider services, CancellationToken cancellationToken);
