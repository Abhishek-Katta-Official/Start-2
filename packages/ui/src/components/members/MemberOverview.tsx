import { humanize } from '../../formatting/humanize';
import { shortDate } from '../../formatting/shortDate';
import { useBureauNames } from '../../hooks/useBureauNames';
import type { MemberOverviewProps } from '../../types/MemberOverviewProps';
import { ActionRow } from '../actions/ActionRow';
import { InfoCard } from '../display/InfoCard';
import { Notice } from '../feedback/Notice';
import { ResponsiveGrid } from '../layout/ResponsiveGrid';
import { MemberLifecyclePanel } from './MemberLifecyclePanel';

export function MemberOverview({ details, onOpenProfile }: MemberOverviewProps) {
  const names = useBureauNames();
  const member = details.member;
  return (
    <>
      {member.mergedIntoMemberId && <Notice tone="info" title="This membership was merged" message="You are viewing the retained member." />}
      <ResponsiveGrid>
        <InfoCard title="Member number" value={member.memberNumber} description={humanize(member.memberType)} />
        <InfoCard title="Status" value={humanize(member.status)} description={member.closureReasonCode ? `Closure reason: ${humanize(member.closureReasonCode)}` : `Active since ${shortDate(member.activatedOn)}`} />
        <InfoCard title="Registered" value={shortDate(member.registeredOn)} description={details.registration ? `${humanize(details.registration.registrationChannel)} · ${details.registration.sourceName ?? ''}` : undefined} />
      </ResponsiveGrid>
      <ResponsiveGrid>
        <InfoCard title="Primary manager" value={details.primaryManager ? humanize(details.primaryManager.relationshipType) : 'None'} description={details.accessRole === 'None' ? undefined : `You view this as ${humanize(details.accessRole)}`} />
        <InfoCard title="Bureau" value={names.tenantName(details.primaryTenant?.tenantId)} description={details.primaryTenant?.externalMemberReference ?? undefined} />
        <InfoCard title="Branch" value={names.branchName(details.currentBranchId)} description={details.tags.length ? `Tags: ${details.tags.map(humanize).join(', ')}` : undefined} />
      </ResponsiveGrid>
      {onOpenProfile && details.accessRole !== 'Manager' && <ActionRow actions={[{ label: 'Open matrimonial profile', onPress: () => onOpenProfile(member.userId), variant: 'gold' }]} />}
      <MemberLifecyclePanel details={details} />
    </>
  );
}
