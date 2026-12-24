import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, describeError } from '@matrimony/ui';
import { useDeskMember } from '../../hooks/useDeskMember';
import type { DeskMemberViewProps } from '../../types/DeskMemberViewProps';
import { DeskMemberContent } from './DeskMemberContent';

export function DeskMemberView({ memberUserId }: DeskMemberViewProps) {
  const detail = useDeskMember(memberUserId);
  return detail.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : detail.isError ? (
    <Notice tone="danger" title={describeError(detail.error) ?? 'This member could not be loaded.'} />
  ) : (
    <DeskMemberContent detail={detail.data} />
  );
}
