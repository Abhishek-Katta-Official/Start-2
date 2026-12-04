using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Mappers;

public static class MatchScoreMapper
{
    public static MatchScore MapToScore(this MatchEvaluation evaluation) =>
        new(evaluation.MaxScore == 0 ? 0 : (int)Math.Round(evaluation.Score * 100m / evaluation.MaxScore), evaluation.MatchedCriteria);
}
