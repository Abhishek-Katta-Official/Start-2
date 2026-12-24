using System.Globalization;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Notifications;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SavedSearchAlertRunner(ISavedSearchRepository savedSearches, ISearchUnitOfWork unitOfWork, SavedSearchMatchLister matches, INotificationRequestPublisher notifications, SearchClock clock, ILogger<SavedSearchAlertRunner> logger)
{
    public const string JobName = "search.saved-alerts";

    private const string SearchLink = "/search";

    public static Task AlertDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<SavedSearchAlertRunner>().AlertAsync(cancellationToken);

    public async Task<int> AlertAsync(CancellationToken cancellationToken)
    {
        var due = (await savedSearches.ListWithAlertsAsync(cancellationToken)).Where(savedSearch => SavedSearchRules.IsDueForAlert(savedSearch.AlertFrequency, savedSearch.LastAlertedOn, clock.Now)).ToList();
        foreach (var savedSearch in due)
        {
            await AlertSafelyAsync(savedSearch, cancellationToken);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return due.Count;
    }

    private async Task AlertSafelyAsync(SavedSearch savedSearch, CancellationToken cancellationToken)
    {
        try
        {
            await AlertOneAsync(savedSearch, cancellationToken);
        }
        catch (BusinessRuleException exception)
        {
            logger.LogInformation("Saved search {SavedSearchId} skipped: {Code}", savedSearch.Id, exception.Code);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "The alert for saved search {SavedSearchId} failed and stays due for the next run", savedSearch.Id);
        }
    }

    private async Task AlertOneAsync(SavedSearch savedSearch, CancellationToken cancellationToken)
    {
        var current = await matches.ListAsync(savedSearch, cancellationToken);
        var fresh = current.Except(savedSearch.KnownCandidateIds).ToList();
        if (savedSearch.LastAlertedOn is not null && fresh.Count > 0) await NotifyAsync(savedSearch, fresh.Count, cancellationToken);
        savedSearch.RecordAlert(current, clock.Now);
    }

    private Task NotifyAsync(SavedSearch savedSearch, int freshCount, CancellationToken cancellationToken) =>
        notifications.PublishAsync(new NotificationRequest(NotificationSourceModules.Search, IdentifyAlert(savedSearch.Id), savedSearch.OwnerUserId, NotificationTemplateCodes.SearchNewMatches, DescribeMatches(savedSearch, freshCount), SearchLink, null, null, null, clock.Now), cancellationToken);

    private Guid IdentifyAlert(Guid savedSearchId) =>
        $"{NotificationTemplateCodes.SearchNewMatches}:{savedSearchId:N}:{clock.Today.DayNumber}".ToDeterministicGuid();

    private static Dictionary<string, string> DescribeMatches(SavedSearch savedSearch, int freshCount) => new()
    {
        ["savedSearchId"] = savedSearch.Id.ToString(),
        ["savedSearchName"] = savedSearch.Name,
        ["newMatchCount"] = freshCount.ToString(CultureInfo.InvariantCulture),
    };
}
