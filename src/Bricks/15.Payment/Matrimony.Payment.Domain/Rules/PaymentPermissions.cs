namespace Matrimony.Payment.Domain.Rules;

public static class PaymentPermissions
{
    public const string OrderCreate = "PAYMENT.ORDER.CREATE";
    public const string OrderViewOwn = "PAYMENT.ORDER.VIEW.OWN";
    public const string InvoiceViewOwn = "PAYMENT.INVOICE.VIEW.OWN";
    public const string RefundRequest = "PAYMENT.REFUND.REQUEST";
    public const string RefundApprove = "PAYMENT.REFUND.APPROVE";
    public const string RefundReject = "PAYMENT.REFUND.REJECT";
    public const string TransactionView = "PAYMENT.TRANSACTION.VIEW";
    public const string OfflineRecord = "PAYMENT.OFFLINE.RECORD";
    public const string OfflineConfirm = "PAYMENT.OFFLINE.CONFIRM";
    public const string ReconciliationView = "PAYMENT.RECONCILIATION.VIEW";
    public const string ReconciliationManage = "PAYMENT.RECONCILIATION.MANAGE";
    public const string GatewayConfigure = "PAYMENT.GATEWAY.CONFIGURE";
    public const string AuditView = "PAYMENT.AUDIT.VIEW";
}
