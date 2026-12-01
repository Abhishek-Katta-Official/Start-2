# Integration sockets

Every external system the platform talks to sits behind a **socket**: an interface in `Matrimony.Integrations.Abstractions` with a development adapter in `Matrimony.Integrations`. Bricks depend only on the interfaces, so a real provider can be plugged in later without touching brick code.

| Socket | Interface | Development adapter | Real providers to plug in | Config key (`Integrations:`) |
|--------|-----------|---------------------|---------------------------|-------------------------------|
| Payments | `IPaymentGateway` | `SimulatedPaymentGateway` (captures instantly) | Razorpay, Stripe | `Payment` = `Simulated` |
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
