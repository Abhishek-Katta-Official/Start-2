using Matrimony.Interest.Domain.Enums;
using static Matrimony.Interest.Domain.Enums.InterestRequestStatus;
using static Matrimony.Interest.Domain.Enums.InterestTransition;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestLifecycle
{
    private static readonly IReadOnlyDictionary<(InterestRequestStatus, InterestTransition), InterestRequestStatus> Transitions =
        new Dictionary<(InterestRequestStatus, InterestTransition), InterestRequestStatus>
        {
            [(Pending, Accept)] = Accepted,
            [(Pending, Decline)] = Declined,
            [(Pending, Withdraw)] = Withdrawn,
            [(Pending, Cancel)] = Cancelled,
            [(Pending, RequestInformation)] = InformationRequested,
            [(Pending, Expire)] = Expired,
            [(Pending, Block)] = Blocked,
            [(Pending, HoldForReview)] = UnderReview,
            [(InformationRequested, RespondInformation)] = ResponseReceived,
            [(InformationRequested, Decline)] = Declined,
            [(InformationRequested, Withdraw)] = Withdrawn,
            [(InformationRequested, Cancel)] = Cancelled,
            [(InformationRequested, Expire)] = Expired,
            [(InformationRequested, Block)] = Blocked,
            [(InformationRequested, HoldForReview)] = UnderReview,
            [(ResponseReceived, Accept)] = Accepted,
            [(ResponseReceived, Decline)] = Declined,
            [(ResponseReceived, RequestInformation)] = InformationRequested,
            [(ResponseReceived, Withdraw)] = Withdrawn,
            [(ResponseReceived, Cancel)] = Cancelled,
            [(ResponseReceived, Expire)] = Expired,
            [(ResponseReceived, Block)] = Blocked,
            [(ResponseReceived, HoldForReview)] = UnderReview,
            [(UnderReview, ClearReview)] = Pending,
            [(UnderReview, Block)] = Blocked,
            [(UnderReview, Cancel)] = Cancelled,
        };

    public static readonly IReadOnlyList<InterestRequestStatus> AwaitingResponse = [Pending, InformationRequested, ResponseReceived];

    public static readonly IReadOnlyList<InterestRequestStatus> Open = [Pending, InformationRequested, ResponseReceived, UnderReview];

    public static InterestRequestStatus Next(InterestRequestStatus status, InterestTransition transition) =>
        Transitions.TryGetValue((status, transition), out var next) ? next : throw InterestErrors.InvalidTransition(status.ToString(), transition.ToString());

    public static bool Allows(InterestRequestStatus status, InterestTransition transition) => Transitions.ContainsKey((status, transition));

    public static bool IsAwaitingResponse(InterestRequestStatus status) => AwaitingResponse.Contains(status);

    public static bool IsOpen(InterestRequestStatus status) => Open.Contains(status);
}
