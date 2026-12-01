# Brick Requirements

> Confluence page 14385264, version 1, pulled 2026-12-01T02:52:59.562Z

Requirements for each of the 20 product bricks (modular monolith modules). Generated in the repository from jira/plan/brickRequirements.json by npm run jira:requirements; each brick folder holds the same file as REQUIREMENTS.md.

|Brick |Group |Schema |SDLC epic |MVP scope |
|01.Identity Identity |Identity & Member |identity |EPIC-09: Authentication & Authorization |Registration, phone OTP, login, JWT + refresh, password reset, roles. MFA, social login and device management in V1. |
|02.Member Member |Identity & Member |member |EPIC-11: Member Profile Management |Member record, profile ownership, membership status, single tenant membership. Multi-bureau membership in V1. |
|03.Profile Profile |Identity & Member |profile |EPIC-11: Member Profile Management |10-step wizard, drafts, completion %, photos, submit, verification, admin approval, duplicate detection, audit (Jira PF-01 to PF-14). |
|04.Preferences Preferences |Identity & Member |preference |EPIC-12: Search & Preferences |All preference groups with priority; hard filters feed Matching. |
|05.Search Search |Discovery & Matching |search |EPIC-12: Search & Preferences |Basic and advanced search, filters, sorting, pagination, saved searches on SQL Server. |
|06.Matching Matching Engine |Discovery & Matching |matching |EPIC-13: Matching Engine |Hard rules, weighted scoring, recommendations, matchmaker overrides. Horoscope matching and explanations in V1. |
|07.Interest Interest |Engagement |engagement |EPIC-15: Communication |Send, accept, reject, withdraw, expire with daily limits. |
|08.Shortlist Shortlist |Engagement |engagement |EPIC-15: Communication |Add, remove, private notes. |
|09.Chat Chat |Engagement |communication |EPIC-15: Communication |One-to-one text chat with read receipts. Attachments and presence in V1. |
|10.Tenant Tenant |Bureau Network |tenant |EPIC-10: Multi-Tenant & Branch Management |Platform and bureau tenants, settings, branding, isolation via TenantId and EF Core global query filters. |
|11.Branch Branch |Bureau Network |tenant |EPIC-10: Multi-Tenant & Branch Management |Branches with staff and members; branch finder. |
|12.Matchmaker Matchmaker |Bureau Network |crm |EPIC-16: CRM & Matchmaker Operations |Matchmaker profiles, assignment, workspace, recommendations, notes. |
|13.Crm CRM |Bureau Network |crm |EPIC-16: CRM & Matchmaker Operations |Leads, sources, assignment, follow-ups, notes, pipeline. |
|14.Subscription Subscription |Commerce |commerce |EPIC-17: Subscription & Payments |Free, Basic, Premium plans with plan features and feature gates. Elite, Luxury, Ultra Luxury, add-ons and coupons in V1. |
|15.Payment Payment |Commerce |payment |EPIC-17: Subscription & Payments |Razorpay checkout, idempotent webhooks, invoices, refunds. Stripe and reconciliation dashboard in V1. |
|16.Verification Verification |Trust & Platform |verification |EPIC-14: Profile Verification & Privacy |Phone, email, photo and profile verification with checklist, remarks, history and badge. ID and professional verification in V1. |
|17.PrivacySafety Privacy & Safety |Trust & Platform |privacy |EPIC-14: Profile Verification & Privacy |Visibility settings, contact unlock, block, report, moderation queue, consent. |
|18.Notification Notification |Trust & Platform |notification |EPIC-15: Communication |In-app, email and SMS for OTP, interests, approvals and payments. WhatsApp and push in V1. |
|19.Admin Administration |Trust & Platform |admin |EPIC-18: Administration & Reporting |Users, roles, permissions, verification queue, configuration, master data, feature flags, audit log. |
|20.Reporting Reporting & Analytics |Trust & Platform |analytics |EPIC-18: Administration & Reporting |Operational reports (members, subscriptions, revenue, interests, verification, CRM). Analytics pipeline later. |
