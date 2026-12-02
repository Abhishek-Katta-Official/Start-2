import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { describeError } from '../../formatting/describeError';
import { useMemberWorkspace } from '../../hooks/useMemberWorkspace';
import type { MemberWorkspaceProps } from '../../types/MemberWorkspaceProps';
import { Notice } from '../Notice';
import { SegmentedTabs } from '../SegmentedTabs';
import { MemberTabContent } from './MemberTabContent';

export function MemberWorkspace({ memberId, onOpenProfile }: MemberWorkspaceProps) {
  const workspace = useMemberWorkspace(memberId);
  return workspace.details.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : !workspace.details.data ? (
    <Notice tone="danger" title={describeError(workspace.details.error) ?? 'This membership could not be loaded.'} message="You may not have access to this member." />
  ) : (
    <>
      <SegmentedTabs tabs={workspace.tabs} active={workspace.tab} onChange={workspace.setTab} />
      <MemberTabContent tab={workspace.tab} details={workspace.details.data} onOpenProfile={onOpenProfile} />
    </>
  );
}
