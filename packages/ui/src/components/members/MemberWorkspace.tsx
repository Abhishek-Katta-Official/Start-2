import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { profilesApi, verificationApi } from '@matrimony/api-client';
import { describeError } from '../../formatting/describeError';
import { useMemberWorkspace } from '../../hooks/useMemberWorkspace';
import type { MemberWorkspaceProps } from '../../types/MemberWorkspaceProps';
import { Notice } from '../feedback/Notice';
import { PhotoRequestInbox } from '../profiles/PhotoRequestInbox';
import { SegmentedTabs } from '../navigation/SegmentedTabs';
import { VerificationCentrePanel } from '../verification/VerificationCentrePanel';
import { MemberTabContent } from './MemberTabContent';
import { SkinTransition } from '../skin/SkinTransition';

const photoRequestsTab = 'Photo requests';

const checksTab = 'Checks';

export function MemberWorkspace({ memberId, onOpenProfile }: MemberWorkspaceProps) {
  const workspace = useMemberWorkspace(memberId);
  return workspace.details.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : !workspace.details.data ? (
    <Notice tone="danger" title={describeError(workspace.details.error) ?? 'This membership could not be loaded.'} message="You may not have access to this member." />
  ) : (
    <>
      <SegmentedTabs tabs={[...workspace.tabs, photoRequestsTab, checksTab]} active={workspace.tab} onChange={workspace.setTab} />
      <SkinTransition transitionKey={workspace.tab} variant="tab">
        {workspace.tab === photoRequestsTab ? (
          <PhotoRequestInbox api={profilesApi.forMember(workspace.details.data.member.userId)} cacheKey={workspace.details.data.member.userId} />
        ) : workspace.tab === checksTab ? (
          <VerificationCentrePanel api={verificationApi.forMember(workspace.details.data.member.userId)} cacheKey={workspace.details.data.member.userId} />
        ) : (
          <MemberTabContent tab={workspace.tab} details={workspace.details.data} onOpenProfile={onOpenProfile} />
        )}
      </SkinTransition>
    </>
  );
}
