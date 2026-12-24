import type { MatchmakerAssignment } from '@matrimony/api-client';
import type { MatchmakerChanges } from './MatchmakerChanges';

export interface MatchmakerAssignmentCardProps {
  assignment: MatchmakerAssignment;
  changes: MatchmakerChanges;
}
