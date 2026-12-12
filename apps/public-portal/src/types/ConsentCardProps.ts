import type { ConsentView } from './ConsentView';

export interface ConsentCardProps {
  consent: ConsentView;
  isConfirming: boolean;
  onAsk: () => void;
  onConfirm: () => void;
  onCancel: () => void;
}
