import type { MemberTabContentProps } from '../../types/MemberTabContentProps';
import { AccessGrantsPanel } from './AccessGrantsPanel';
import { LinkedUsersPanel } from './LinkedUsersPanel';
import { MemberBureauPanel } from './MemberBureauPanel';
import { MemberConsentsPanel } from './MemberConsentsPanel';
import { MemberHistoryPanel } from './MemberHistoryPanel';
import { MemberMergePanel } from './MemberMergePanel';
import { MemberOverview } from './MemberOverview';
import { MemberRelationshipsPanel } from './MemberRelationshipsPanel';
import { MemberRequestsPanel } from './MemberRequestsPanel';
import { MemberTagsPanel } from './MemberTagsPanel';

export function MemberTabContent({ tab, details, onOpenProfile }: MemberTabContentProps) {
  return tab === 'Linked users' ? <LinkedUsersPanel details={details} />
    : tab === 'Access grants' ? <AccessGrantsPanel details={details} />
    : tab === 'Bureau' ? <MemberBureauPanel details={details} />
    : tab === 'Relationships' ? <MemberRelationshipsPanel details={details} />
    : tab === 'Consents' ? <MemberConsentsPanel details={details} />
    : tab === 'Tags' ? <MemberTagsPanel details={details} />
    : tab === 'History' ? <MemberHistoryPanel details={details} />
    : tab === 'Requests' ? <MemberRequestsPanel details={details} />
    : tab === 'Merge' ? <MemberMergePanel details={details} />
    : <MemberOverview details={details} onOpenProfile={onOpenProfile} />;
}
