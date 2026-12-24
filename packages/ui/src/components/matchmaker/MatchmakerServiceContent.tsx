import { useMatchmakerChanges } from '../../hooks/useMatchmakerChanges';
import { describeError } from '../../formatting/describeError';
import type { MatchmakerServiceContentProps } from '../../types/MatchmakerServiceContentProps';
import { ActionRow } from '../actions/ActionRow';
import { Notice } from '../feedback/Notice';
import { MatchmakerActivityList } from './MatchmakerActivityList';
import { MatchmakerAssignmentCard } from './MatchmakerAssignmentCard';
import { MatchmakerPastList } from './MatchmakerPastList';
import { MatchmakerPermissionCard } from './MatchmakerPermissionCard';
import { MatchmakerProposalList } from './MatchmakerProposalList';

export function MatchmakerServiceContent({ service, api, cacheKey, onViewProfile, onFindBureau }: MatchmakerServiceContentProps) {
  const changes = useMatchmakerChanges(api, cacheKey);
  return (
    <>
      {!!changes.error && <Notice tone="danger" title={describeError(changes.error) ?? ''} />}
      {service.assignment ? (
        <>
          <MatchmakerAssignmentCard assignment={service.assignment} changes={changes} />
          <MatchmakerPermissionCard key={service.permission?.id ?? 'none'} service={service} changes={changes} />
        </>
      ) : (
        <>
          <Notice tone="info" title="You do not have a matchmaker yet" message="A local marriage bureau can look after your search." />
          {onFindBureau && <ActionRow actions={[{ label: 'Find a bureau', onPress: onFindBureau }]} />}
        </>
      )}
      {(service.assignment || service.proposals.length > 0) && <MatchmakerProposalList service={service} changes={changes} onViewProfile={onViewProfile} />}
      <MatchmakerActivityList activity={service.activity} />
      <MatchmakerPastList assignments={service.pastAssignments} />
    </>
  );
}
