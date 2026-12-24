using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed record DeskCase(MatchmakerAssignment Assignment, bool IsMine, bool HoldsRecording);
