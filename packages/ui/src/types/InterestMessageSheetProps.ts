import type { InterestActionRequest } from '@matrimony/api-client';

export interface InterestMessageSheetProps {
  isVisible: boolean;
  title: string;
  onConfirm: (request: InterestActionRequest) => void;
  onClose: () => void;
}
