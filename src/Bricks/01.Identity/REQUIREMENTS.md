# Identity - Requirements

**Brick:** 01.Identity (Identity & Member)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Let guests register and sign in securely, and give every user a role that decides what they can do on each portal.

## 2. Actors

- Guest
- Member
- Matchmaker
- Bureau Admin
- Platform Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Register, sign in, reset password |
| Data Entry Portal | Staff sign in |
| Metadata Portal | Admin sign in, role management |

## 4. User stories

| ID | Story |
|----|-------|
| US-01-01 | As a guest, I want to register with my phone number or email so that I can create a profile. |
| US-01-02 | As a member, I want to sign in with an OTP or password so that I can access my account from any device. |
| US-01-03 | As a member, I want to reset my password if I forget it. |
| US-01-04 | As a platform admin, I want to assign roles so that staff only see what their role allows. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-01-01 | Register with mobile number (primary) or email, verified by OTP. |
| FR-01-02 | Sign in with password or OTP; optional Google / Apple sign-in. |
| FR-01-03 | Issue JWT access tokens and refresh tokens; revoke on sign-out. |
| FR-01-04 | Support roles: Member, Matchmaker, BureauAdmin, PlatformAdmin. |
| FR-01-05 | Password reset through OTP to the registered phone or email. |
| FR-01-06 | Lock the account after repeated failed sign-in attempts. |
| FR-01-07 | Record every sign-in in the audit log with device and IP. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-01-01 | One account per mobile number. |
| BR-01-02 | Staff accounts (Matchmaker, BureauAdmin) always belong to a tenant. |
| BR-01-03 | Tokens carry the tenant id so every request is tenant-scoped. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-01-01 | Passwords hashed with a modern algorithm (e.g. ASP.NET Core Identity defaults). |
| NFR-01-02 | OTP valid for 5 minutes, limited resend rate. |
| NFR-01-03 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-01-04 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- UserAccount: Id, PhoneNumber, Email, PasswordHash, Role, TenantId, Status, LastSignInOn

## 9. Integration events

- Publishes `UserRegistered`, `UserSignedIn`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Which social sign-in providers are required at launch?
- [ ] Is two-factor sign-in required for staff?
