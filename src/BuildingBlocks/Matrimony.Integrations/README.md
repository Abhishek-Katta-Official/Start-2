# Integration sockets

Every external system the platform talks to sits behind a **socket**: an interface in `Matrimony.Integrations.Abstractions` with a development adapter in `Matrimony.Integrations`. Bricks depend only on the interfaces, so a real provider can be plugged in later without touching brick code.

| Socket | Interface | Development adapter | Real providers to plug in | Config key (`Integrations:`) |
|--------|-----------|---------------------|---------------------------|-------------------------------|
| Payments | `IPaymentGateway` | `SimulatedPaymentGateway` (captures instantly) | Payment plug-in service (`PaymentPluginGateway`: Razorpay, Cashfree), Stripe | `Payment` = `Simulated` or `PaymentPlugin` |
| Notifications | `INotificationChannel` per channel, `INotificationDispatcher` | `LoggingNotificationChannel` (writes template, channel and masked recipient to the log, never the values) | SendGrid / SES (Email), MSG91 / Twilio (SMS), WhatsApp Business, FCM / APNs (Push) | `Notifications` = `Log` |
| OTP delivery | `IOtpDelivery` | `SmsOtpDelivery` (through the SMS channel) | Any SMS channel | follows `Notifications` |
| File storage | `IFileStorage` | `LocalDiskFileStorage` (`App_Data/files`) | Azure Blob Storage | `FileStorage` = `LocalDisk` |
| ID verification | `IIdentityDocumentVerifier` | `ManualReviewDocumentVerifier` (always manual review) | DigiLocker, IDfy, Signzy | `IdentityVerification` = `ManualReview` |
| Malware scanning | `IMalwareScanner` | `TestSignatureMalwareScanner` (refuses only the standard EICAR test file; not protection) | ClamAV, Microsoft Defender for Storage | `MalwareScanning` = `TestSignature` |
| Cache | `ICacheStore` | `MemoryCacheStore` | Redis | `Cache` = `Memory` |
| Background jobs | `IBackgroundJobScheduler` | `InProcessBackgroundJobScheduler` | Hangfire | `BackgroundJobs` = `InProcess` |
| Event bus | `IEventBus`, `IIntegrationEventHandler`, `IntegrationEvent` | `InProcessEventBus` (every handler in its own DI scope) | Azure Service Bus or RabbitMQ (owner request R-38) | `EventBus` = `InProcess` |
| Real-time push | `IRealtimePublisher` | `SignalRRealtimePublisher` (project `Matrimony.Integrations.SignalR`, hub `/hubs/realtime`, API host only); `NullRealtimePublisher` when switched off | Redis backplane for 2+ API pods (owner request R-39), or Azure SignalR Service | `Realtime` = `SignalR` or `None`; `RealtimeBackplane` = `None` or `Redis` |

Both hosts call `AddIntegrationSockets(configuration)`. Choosing a provider that is not installed stops the host at startup with a clear message.

## Event bus (story BL-20-05)

The bus carries integration events between bricks without the bricks referencing each other. The envelope `IntegrationEvent` has `EventId` (Guid v7), `EventType` (`<module>.<event>.v<n>`), `SchemaVersion`, `SourceModule`, `OccurredOn`, `TenantId`, `CorrelationId` and `PayloadJson` (at most 64 KB, ids and codes only; a larger payload is refused with `ArgumentException` before any handler runs).

Publishing from a brick:

1. Write the outbox row in the same save as the business change (unchanged).
2. In the outbox dispatcher, after commit, build the envelope and call `IEventBus.PublishAsync`. Use the outbox message id as `EventId`, so a retry carries the same id. Never publish inside a business transaction.
3. If `PublishAsync` throws (the in-process bus throws `IntegrationEventDeliveryException` naming the failed subscribers), record the error on the outbox row and retry it later. Delivery is at least once.

Subscribing: implement `IIntegrationEventHandler` (`EventType`, a unique `SubscriberName`, `HandleAsync`) and register it in the brick's own registration class (`services.AddScoped<IIntegrationEventHandler, MyHandler>()`). Make the handler idempotent through an inbox keyed by `(SourceModule, EventId)`. `InProcessEventBus` resolves each matching handler in a new DI scope and runs them one after another; one failing handler does not stop the others, and failures are logged with the event type, event id and subscriber name only (never the payload). An event without subscribers is logged at Debug.

`IntegrationEventSerializer` (System.Text.Json web defaults) builds an envelope from an `IntegrationEventHeader` and a payload record, reads the payload back, and checks the size.

Adding a broker adapter (R-38): create `Matrimony.Integrations.AzureServiceBus` (or `.RabbitMq`) with an `IEventBus` that sends the envelope to a topic named after `EventType`, and a hosted receiver that maps each handler's `SubscriberName` to a durable subscription, so failures are retried per subscriber. Register it for a new provider name next to `InProcess` in `IntegrationRegistration.AddMessagingSocket`, set `Integrations:EventBus`, and keep the connection string in the secret store (`matrimony-bus-connection`).

## Real-time push (story BL-20-08)

Bricks push a small hint to a member's open portals through `IRealtimePublisher.PublishToUserAsync` / `PublishToUsersAsync` with a `RealtimeMessage` (`Topic` from `RealtimeTopics`, `PayloadJson` with ids, sequences, counts and type codes only, at most 4 KB, and `OccurredOn`). The client then fetches the content through the REST API, which re-authorizes. A payload over 4 KB is refused with `ArgumentException` before anything is sent; a delivery problem never throws: the failed send is logged with the topic and the recipient count only.

- `Matrimony.Integrations.SignalR` needs the ASP.NET Core framework, so it is its own project and only the API host references it. `AddRealtimeHub(configuration)` (after `AddIntegrationSockets`) replaces the `NullRealtimePublisher` with `SignalRRealtimePublisher`; `MapRealtimeHub()` (after authentication and authorization) maps `RealtimeHub` at `/hubs/realtime`.
- Transport: WebSockets only, so clients connect with `skipNegotiation` and no sticky sessions are needed. Keep-alive 15 s, client timeout 30 s, at most 4 KB per received message, `CloseOnAuthenticationExpiration` closes a connection when its 15-minute access token expires and the client reconnects with a fresh one.
- Authentication: the platform JWT. Browsers cannot send headers on a WebSocket, so `RealtimeJwtQueryTokenConfiguration` (an `IPostConfigureOptions<JwtBearerOptions>`, no Identity change) reads `access_token` from the query string, on `/hubs/realtime` only. Session revalidation runs as for REST, so a revoked session is refused with 401.
- Groups: each connection joins exactly one group, `user:{sub}`, on connect; a connection without a valid `sub` is aborted. The hub has no client-callable methods, so a client cannot join another user's group or broadcast.
- Origins: when `Cors:PortalOrigins` is set (development, compose), `RealtimeOriginMiddleware` refuses WebSocket upgrades to `/hubs/realtime` from other browser origins with 403. Requests without an `Origin` header and requests whose `Origin` names the API's own host (React Native sends that) are accepted. In the cluster the list is empty and the Gateway applies CORS; browsers do not apply CORS to WebSockets, so there the hub accepts any origin and relies on the bearer token, which is never sent automatically.
- Backplane: `RealtimeBackplane = Redis` sends every publish through Redis (channel prefix `matrimony-realtime`) so a connection on another pod receives it. It needs `ConnectionStrings:Redis` from the environment or the secret store; without it the host stops at startup. Required whenever the API runs more than one replica.
- Kill switch: `Realtime = None` registers `NullRealtimePublisher` and maps no hub; the portals fall back to polling. The MCP host always uses `None`.

### Portal client (story BL-20-09)

`@matrimony/api-client` owns the only connection (`realtime/realtimeClient`, not exported); screens never build hub connections or call `fetch`.

- `useRealtimeConnection()` is called once in the Public Portal root layout. It connects while a user is signed in (keyed by user id) and stops, without reconnecting, on sign-out. The hub URL is the configured API base URL plus `/hubs/realtime`; the transport is WebSockets with `skipNegotiation`.
- The access token comes from the in-memory session store, refreshed once when it is within 30 s of expiry; the realtime client never stores it. When the server closes the connection (token expiry, deploy, network), it reconnects after 0, 2, 5, 10, then every 30 s, each plus jitter (`realtimeRetryDelay`).
- `useRealtimeStatus()` returns `connecting`, `connected` or `offline`; connection errors never become `ApiError`. Screens show "Live updates paused. We'll keep checking." with `Notice` when not connected.
- `useRealtimeTopic(realtimeTopics.notificationCreated, handler)` runs the handler for each message on that topic and unsubscribes on unmount. After a reconnect, subscribers of `realtimeTopics.reconnected` (`realtime.reconnected`, client side only) are called so screens refetch what they may have missed.
- `useRealtimeAwareInterval(10_000)` returns the interval while not connected and `false` once connected; use it as React Query's `refetchInterval` on every realtime-backed query, so polling runs only as a fallback.
- Unit tests: `npm test` in `packages/api-client` (Node's test runner over `src/realtime/tests`).

## Notification safety (story NTF-15)

- Adapters never log `NotificationMessage.Values` (OTP codes, reset tokens, invitation links). They log the channel, the template code, the recipient masked by `RecipientMask` (`******3210`, `r***@e***.com`; user ids stay as they are) and the value count.
- A failed send is a receipt, not an exception: `IsAccepted = false` with `FailureKind` and `FailureCode`.
  - `Transient` (the Notification brick may retry): timeouts, `429`, `5xx`, an unreachable provider and any unexpected exception (`timeout`, `rate_limited`, `provider_unavailable`, `provider_unreachable`, `unexpected_error`).
  - `Permanent` (never retried): an undeliverable recipient (`invalid_recipient`, checked by `RecipientValidator`) and any other `4xx` rejection (`provider_rejected`).
- A real channel adapter wraps its provider call in `try`/`catch` and returns `ProviderFailureClassifier.Classify(exception).ToReceipt(provider)`, or `Classify(response.StatusCode)` for a non-success response; it throws `InvalidRecipientException` when the provider says the address is wrong.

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
