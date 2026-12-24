import type { MatchmakerActionOption } from './MatchmakerActionOption';
import type { MatchmakerActivity } from './MatchmakerActivity';
import type { MatchmakerAnswerReason } from './MatchmakerAnswerReason';
import type { MatchmakerAssignment } from './MatchmakerAssignment';
import type { MatchmakerPermission } from './MatchmakerPermission';
import type { MatchmakerProposal } from './MatchmakerProposal';

export interface MatchmakerService {
  assignment: MatchmakerAssignment | null;
  permission: MatchmakerPermission | null;
  actions: MatchmakerActionOption[];
  dayOptions: number[];
  answerReasons: MatchmakerAnswerReason[];
  proposals: MatchmakerProposal[];
  activity: MatchmakerActivity[];
  pastAssignments: MatchmakerAssignment[];
}
