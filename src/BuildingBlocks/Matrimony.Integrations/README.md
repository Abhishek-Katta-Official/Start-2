# Integration sockets

Every external system the platform talks to sits behind a **socket**: an interface in `Matrimony.Integrations.Abstractions` with a development adapter in `Matrimony.Integrations`. Bricks depend only on the interfaces, so a real provider can be plugged in later without touching brick code.

| Socket | Interface | Development adapter | Real providers to plug in | Config key (`Integrations:`) |
|--------|-----------|---------------------|---------------------------|-------------------------------|
| Payments | `IPaymentGateway` | `SimulatedPaymentGateway` (captures instantly) | Payment plug-in service (`PaymentPluginGateway`: Razorpay, Cashfree), Stripe | `Payment` = `Simulated` or `PaymentPlugin` |
| Notifications | `INotificationChannel` per channel, `INotificationDispatcher` | `LoggingNotificationChannel` (writes to the log) | SendGrid / SES (Email), MSG91 / Twilio (SMS), WhatsApp Business, FCM / APNs (Push) | `Notifications` = `Log` |
| OTP delivery | `IOtpDelivery` | `SmsOtpDelivery` (through the SMS channel) | Any SMS channel | follows `Notifications` |
| File storage | `IFileStorage` | `LocalDiskFileStorage` (`App_Data/files`) | Azure Blob Storage | `FileStorage` = `LocalDisk` |
| ID verification | `IIdentityDocumentVerifier` | `ManualReviewDocumentVerifier` (always manual review) | DigiLocker, IDfy, Signzy | `IdentityVerification` = `ManualReview` |
| Cache | `ICacheStore` | `MemoryCacheStore` | Redis | `Cache` = `Memory` |
| Background jobs | `IBackgroundJobScheduler` | `InProcessBackgroundJobScheduler` | Hangfire | `BackgroundJobs` = `InProcess` |

Both hosts call `AddIntegrationSockets(configuration)`. Choosing a provider that is not installed stops the host at startup with a clear message.

## Plugging in a real provider (example: Razorpay)

1. Create `src/BuildingBlocks/Matrimony.Integrations.Razorpay` referencing `Matrimony.Integrations.Abstractions` and the Razorpay SDK.
2. Implement `IPaymentGateway` in `RazorpayPaymentGateway` (create order, verify the webhook signature with the webhook secret, refund).
3. Add `AddRazorpayPaymentGateway(configuration)` that registers it, and call it from the hosts before `AddIntegrationSockets` (sockets use `TryAdd`, so the real adapter wins).
4. Set `Integrations:Payment` to `Razorpay` and teach `ProviderSelection` about the new value.
5. Keep secrets (key id, key secret, webhook secret) in environment variables or a secret store, never in `appsettings*.json`.

## Payment plug-in (`Integrations:Payment` = `PaymentPlugin`)

`Matrimony.Integrations.PaymentPlugin` connects the Payment brick to the separate Payment plug-in service (the `payment-gateway` repository next to this one). The plug-in owns the gateway accounts (Razorpay primary, Cashfree failover, a FAKE test provider) and the hosted payment page; this adapter only talks to its server-to-server API.

| Step | Plug-in call | Adapter |
|------|--------------|---------|
| Token | `POST /oauth/token` (client credentials, HTTP Basic), cached until 30 s before expiry | `PaymentPluginTokenProvider` |
| Order | `POST /v1/orders` with `Idempotency-Key: order-<PAY number>` | `PaymentPluginGateway.CreateOrderAsync` |
| Checkout | `POST /v1/orders/{id}/checkout-sessions` with `ReturnUrl?order=<PAY number>`; the returned `checkoutUrl` goes to the portal, which sends the member there and shows `/payments/return` afterwards | same |
| Webhook | `POST /api/payments/webhooks/PaymentPlugin`; `Pay-Signature` = `v1=hex(HMAC-SHA256(secret, id.timestamp.body))`, timestamp within 5 minutes | `PaymentPluginSignatureVerifier`, `PaymentPluginWebhookReader` |
| Refund | `POST /v1/orders/{id}/refunds` with `Idempotency-Key: refund-<order>-<amount>` | `PaymentPluginGateway.RefundAsync` |

Only `order.paid` (captured, amount and currency checked), `order.expired` / `order.cancelled` (failed) and `refund.processed` change an order; other events are recorded and ignored, because the customer can still retry on the hosted page.

Set up:

1. Run the plug-in (`./scripts/dev.ps1` in `payment-gateway`). Its seed prints an API client id and secret; on its dashboard add `http://localhost:8081/payments/return` to the allowed return URLs and register the webhook URL `http://localhost:5001/api/payments/webhooks/PaymentPlugin` to get the signing secret.
2. Keep the secrets out of `appsettings*.json`: `dotnet user-secrets --project src/Host/Matrimony.Api set Integrations:PaymentPlugin:ClientId <id>` (also `ClientSecret`, `WebhookSecret`), or environment variables `Integrations__PaymentPlugin__ClientSecret`.
3. Set `Integrations:Payment` to `PaymentPlugin`. Missing settings stop the host at startup with the names of the missing keys.
