import { DataTable } from '@matrimony/ui';
import { mapOfflineRows, mapOrderRows, mapRefundRows, orderNumbersOf } from '../../mappers/paymentDeskMapper';
import type { PaymentDeskAsideProps } from '../../types/PaymentDeskAsideProps';

export function PaymentDeskTable({ desk }: PaymentDeskAsideProps) {
  return desk.tab === 'Offline to confirm' ? (
    <DataTable title="Offline payments" columns={['Order', 'Method', 'Received', 'Amount', 'Status']} rows={mapOfflineRows(desk.offline.data, orderNumbersOf(desk.orders.data), desk.tab, desk.select)} emptyMessage="Nothing to confirm." hasStatusColumn />
  ) : desk.tab === 'Refunds to approve' ? (
    <DataTable title="Refund requests" columns={['Refund', 'Reason', 'Requested', 'Amount', 'Status']} rows={mapRefundRows(desk.refunds.data, desk.tab, desk.select)} emptyMessage="No refunds waiting." hasStatusColumn />
  ) : (
    <DataTable title="Orders" columns={['Order', 'Purpose', 'Gateway', 'Amount', 'Status']} rows={mapOrderRows(desk.orders.data, desk.tab, desk.select)} emptyMessage="No orders in this view." hasStatusColumn />
  );
}
