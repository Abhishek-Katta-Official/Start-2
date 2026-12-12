import { paymentAdministrationApi } from '@matrimony/api-client';

type SettlementDecision = (settlementId: string, note: string | null) => Promise<unknown>;

export const settlementDecisions: Readonly<Record<'refund' | 'offline', { approve: SettlementDecision; reject: SettlementDecision }>> = {
  refund: { approve: paymentAdministrationApi.approveRefund, reject: paymentAdministrationApi.rejectRefund },
  offline: { approve: paymentAdministrationApi.confirmOfflinePayment, reject: paymentAdministrationApi.rejectOfflinePayment },
};
