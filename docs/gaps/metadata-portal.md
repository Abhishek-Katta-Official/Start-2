# Metadata Portal — gap analysis

Purpose: platform admins control the whole application UI, the preference settings allocated to users, user management and permissions, and the back office. Design: Figma 03 Screens › Metadata Portal (Control Center).

## 1. Screens

| Screen | Route | Status | What is missing | Story |
|--------|-------|--------|-----------------|-------|
| Overview | `/` | Partial | Platform dashboards and trends | BL-18-04 |
| Users | `/users` | Partial | Create and invite users; edit user; contacts and audit tabs; export | BL-09-07, ID-16 |
| Roles | `/roles` | Done | Role expiry in assignments | ID-13 |
| Permissions | `/permissions` | Done | Delegated (tenant/branch) administration limits | ID-13 |
| Portal UI | `/portal-ui` | Partial | Reorder navigation, edit labels, preview before publishing | BL-18-11 |
| Preferences | `/preferences` | Partial | Profiles are saved and allocated but not applied to members' privacy and notification settings | BL-18-12, BL-14-06, BL-15-07 |
| Back office | `/back-office` | Partial | Refunds through `IPaymentGateway`; account merges; linking a case to a member | BL-18-13 |
| Master Data | `/master-data` | Partial | Read-only; adding and retiring values | BL-18-01 |
| Plans | `/plans` | Partial | Editing plans and feature gates | BL-18-02 |
| Tenants | `/tenants` | Missing | Placeholder only; onboarding, approve, suspend | BL-10-02, BL-10-05 |
| Identity configuration | — | Missing | Registration, password, verification, MFA and session settings | ID-16 |
| Audit log | `/audit` | Missing | Field change history exists in the API (`/api/admin/history`) | BL-18-05 |
| Notification templates | `/notifications` | Missing | — | BL-15-11 |
| Reports | `/reports` | Missing | — | BL-18-06 |

## 2. Rules not enforced yet

- Configuration has draft, publish and discard, but no rollback to an earlier version or scheduled publishing (BL-18-14).
- Only the Portal UI settings are read by the portals; preference profiles and allocations are not read by any brick yet (BL-18-12).
