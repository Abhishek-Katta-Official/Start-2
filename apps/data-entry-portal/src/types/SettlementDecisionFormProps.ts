export interface SettlementDecisionFormProps {
  kind: 'refund' | 'offline';
  settlementId: string;
  onDone: () => void;
}
