import type { InterestDeclineRequest } from '@matrimony/api-client';

export interface DeclineReasonSheetProps {
  isVisible: boolean;
  personName: string;
  onConfirm: (request: InterestDeclineRequest) => void;
  onClose: () => void;
}
