export interface ChatSafetyActionsProps {
  canClose: boolean;
  isReported: boolean;
  onClose: () => void;
  onReport: (reportType: string) => void;
}
