import type { BlockedMemberView } from './BlockedMemberView';

export interface BlockedMemberCardProps {
  member: BlockedMemberView;
  isConfirming: boolean;
  onAsk: () => void;
  onConfirm: () => void;
  onCancel: () => void;
}
