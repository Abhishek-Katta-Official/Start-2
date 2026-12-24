import { useState } from 'react';
import { shortDate } from '../../formatting/shortDate';
import { describeAssignment } from '../../mappers/matchmakerMapper';
import type { MatchmakerAssignmentCardProps } from '../../types/MatchmakerAssignmentCardProps';
import { OverflowMenu } from '../actions/OverflowMenu';
import { Notice } from '../feedback/Notice';
import { FormCard } from '../layout/FormCard';
import { MatchmakerChangeRequestForm } from './MatchmakerChangeRequestForm';

export function MatchmakerAssignmentCard({ assignment, changes }: MatchmakerAssignmentCardProps) {
  const [isAsking, setIsAsking] = useState(false);
  const send = (reason: string) => [changes.requestChange(reason), setIsAsking(false)];
  return (
    <FormCard title={assignment.displayName} subtitle={describeAssignment(assignment)}>
      {assignment.changeRequestedOn ? (
        <Notice tone="info" title={`You asked for another matchmaker on ${shortDate(assignment.changeRequestedOn)}`} message="Your branch can see your request. Your matchmaker cannot read the reason." />
      ) : isAsking ? (
        <MatchmakerChangeRequestForm onSend={send} onCancel={() => setIsAsking(false)} isBusy={changes.isBusy} />
      ) : (
        <OverflowMenu title={assignment.displayName} actions={[{ label: 'Ask for another matchmaker', onPress: () => setIsAsking(true) }]} />
      )}
    </FormCard>
  );
}
