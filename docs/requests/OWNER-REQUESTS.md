# Owner requests

These are things only the owner can provide: accounts, credentials, decisions and assets. The platform runs today on development (mock) adapters, so nothing here blocks local work. Each item lists what it unlocks, where it goes, and what works meanwhile.

Agents add to this list in lifecycle steps 3 and 4 (see [DELIVERY-LIFECYCLE.md](../process/DELIVERY-LIFECYCLE.md)). Never paste secrets into chat, code or `appsettings*.json`: put them in the git-ignored `appsettings.Secrets.json` (template: `appsettings.Secrets.example.json`) or in environment variables, then mark the item **Provided**.

| # | Need | Unlocks | Where it goes | Meanwhile | Status |
|---|------|---------|---------------|-----------|--------|
| R-01 | Razorpay test and live keys (key id, key secret, webhook secret), or Cashfree equivalents, for the Payment plug-in service | Real checkout, webhooks and refunds (EPIC-17, JP2-12) | Payment plug-in service secrets; `Integrations:Payment = PaymentPlugin` | `SimulatedPaymentGateway` | Open |
| R-02 | SMS provider account (for example MSG91, Twilio or Gupshup) with a DLT-registered sender ID and OTP template (India) | Real OTP delivery; turning off `ExposeCodeInResponse` | Secrets: `Integrations:Sms:*` | OTP shown on screen in Development | Open |
| R-03 | Email provider (for example SendGrid, Amazon SES or Azure Communication Services) and a sending domain with SPF, DKIM and DMARC | Password reset, receipts, alerts | Secrets: `Integrations:Email:*` | `LoggingNotificationChannel` | Open |
| R-04 | WhatsApp Business API (Meta Cloud API or a BSP) with approved templates | Interest, match and payment notices on WhatsApp | Secrets: `Integrations:WhatsApp:*` | Logged only | Open |
| R-05 | Push notifications: a Firebase project (FCM) and Apple APNs key, or Expo push credentials | Native push in the apps | Secrets and EAS credentials | In-app notices only | Open |
| R-06 | Azure subscription: Blob Storage account, Azure Cache for Redis, App Service or Container Apps, Azure SQL | Production hosting, file storage, cache, Hangfire storage | Environment variables of the hosted apps | LocalDisk, Memory and InProcess adapters with LocalDB | Open |
| R-07 | ID verification / KYC provider (for example DigiLocker partner, Signzy, IDfy or HyperVerge) | Automated document and identity checks (Verification brick) | Secrets: `Integrations:IdentityVerification:*` | `ManualReviewDocumentVerifier` (staff review) | Open |
| R-08 | Domain names for the three portals and the API, plus TLS | Public URLs, webhook URLs, CORS origins, email domain | DNS and hosting | localhost ports 8081-8083 and 5001 | Open |
| R-09 | Apple Developer and Google Play Console accounts | Store builds of the Android and iOS apps | EAS project settings | Web portals and Expo Go | Open |
| R-10 | Legal texts: terms, privacy policy, consent wording, refund policy, community guidelines (reviewed for India's DPDP Act 2023) | Real consent versions in PrivacySafety; checkout policy links | `ConsentText` seed or Metadata Portal | Placeholder wording | Open |
| R-11 | Final plan prices, durations and entitlements for FREE … ULTRA_LUXURY and BUREAU_SERVICE; GST registration and invoice details | Correct pricing, tax invoices | Metadata Portal → Plans | Seeded sample prices | Open |
| R-12 | Brand assets: logo, app icon, splash screen, and fonts licence confirmation (Playfair Display, Inter) | Store listings and branded portals | `design/` and app assets | Default Expo assets | Open |
| R-13 | A real second staff user per bureau for maker-checker testing (refund approval, offline payment confirmation, suspensions) | Testing four-eyes rules with real people | Data Entry Portal → staff | Seeded staff 9000000001-03 | Open |
| R-14 | Decision: video and voice calls in chat (vendor such as Agora, Twilio or 100ms) — yes or no, and when | Calls feature from the competitor gaps | Lifecycle step 3 | Text chat only | Open |
| R-15 | Decision: horoscope / kundli matching provider or in-house rules | Detailed horoscope compatibility | Matching brick | In-house basic rules (`HoroscopeCompatibility`) | Open |
| R-16 | Optional: an app-review analytics tool (for example AppFollow, Appfigures or Sensor Tower) or a one-off export of Google Play and App Store reviews for the main Indian matrimony apps | Measured complaint frequency for `docs/market/gaps.md` instead of a sample of visible reviews | Lifecycle steps 1-2 | Public store listings and consumer complaint sites, sampled by hand | Open |
