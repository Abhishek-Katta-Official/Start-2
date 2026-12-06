import { ActionRow, Notice } from '@matrimony/ui';
import type { ChatSafetyActionsProps } from '../../types/ChatSafetyActionsProps';

export function ChatSafetyActions({ canClose, isReported, onClose, onReport }: ChatSafetyActionsProps) {
  return isReported ? (
    <Notice tone="success" title="Thank you. Our safety team will review this conversation." />
  ) : (
    <ActionRow
      actions={[
        ...(canClose ? [{ label: 'Close conversation', onPress: onClose, variant: 'secondary' as const }] : []),
        { label: 'Report harassment', onPress: () => onReport('Harassment'), variant: 'ghost' as const },
        { label: 'Report scam', onPress: () => onReport('Scam'), variant: 'ghost' as const },
      ]}
    />
  );
}
