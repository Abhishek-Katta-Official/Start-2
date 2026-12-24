import type { DeskMember } from './DeskMember';
import type { MatchmakerActionOption } from './MatchmakerActionOption';
import type { MatchmakerActivity } from './MatchmakerActivity';
import type { MatchmakerAssignment } from './MatchmakerAssignment';
import type { MatchmakerPermission } from './MatchmakerPermission';
import type { MatchmakerProposal } from './MatchmakerProposal';

export interface DeskMemberDetail {
  member: DeskMember;
  isMine: boolean;
  canRecordPermission: boolean;
  permission: MatchmakerPermission | null;
  actions: MatchmakerActionOption[];
  dayOptions: number[];
  proposals: MatchmakerProposal[];
  activity: MatchmakerActivity[];
  pastAssignments: MatchmakerAssignment[];
}
