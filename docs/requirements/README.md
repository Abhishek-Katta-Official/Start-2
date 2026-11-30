# Requirements by journey phase

The platform requirements are grouped into the 7 phases of the Master User Journey. Each phase file has goals, the end-to-end flow, user stories with Given / When / Then acceptance criteria, functional requirements, business rules, APIs, events and the bricks involved.

Generated from `jira/plan/journeyPhases.json` by `npm run jira:phases`. Edit the JSON, not these files.

```mermaid
flowchart LR
  subgraph P1[Phase 1 Onboarding]
    A[Discover] --> B[Registration] --> C[Profile Creation] --> D[Verification]
  end
  subgraph P2[Phase 2 Matchmaking Path]
    E{Choose path}
    E -->|Self-service| F[Choose Plan] --> G[Search & Filter] --> H[View Matches]
    E -->|Assisted| I[Choose Branch / Matchmaker] --> J[Subscribe Bureau] --> K[Matchmaker Verifies] --> L[Matchmaker Searches DB]
  end
  subgraph P3[Phase 3 Match Engine]
    M[Hard Filters + Score + Horoscope + Override] --> N[Recommendations]
  end
  subgraph P4[Phase 4 Engagement]
    O[Shortlist] --> Q[Send Interest] --> R{Accepted?}
  end
  subgraph P5[Phase 5 Connection]
    S[Chat] --> T[Contact Unlock / Meeting]
  end
  subgraph P6[Phase 6 Outcome]
    U[Family Discussion] --> V[Relationship] --> W[Marriage]
  end
  D --> E
  H --> M
  L --> M
  N --> O
  R -->|Yes| S
  R -->|No| X[Rejected / Expired]
  T --> U
```

**Phase 7 (cross-cutting, every step):** Privacy & Safety | Notifications | Audit Log | Tenant Isolation | Subscription Feature Gates.

| Phase | Focus | Stories | Points | Implemented | Main bricks |
|----|----|----|----|----|----|
| [1. Onboarding](phase-1-onboarding.md) | From guest to a verified, published profile | 14 | 65 | 12 | 01.Identity, 02.Member, 03.Profile, 04.Preferences, 16.Verification |
| [2. Matchmaking Path](phase-2-matchmaking-path.md) | Self-service matrimony or an assisted local bureau | 13 | 63 | 11 | 02.Member, 03.Profile, 04.Preferences, 05.Search, 10.Tenant, 11.Branch, 12.Matchmaker, 14.Subscription |
| [3. Match Engine & Recommendations](phase-3-match-engine-recommendations.md) | Hard filters + score + horoscope + matchmaker override | 7 | 37 | 0 | 06.Matching, 04.Preferences, 03.Profile, 12.Matchmaker |
| [4. Engagement](phase-4-engagement.md) | Shortlist, send interest, accept or decline | 6 | 21 | 0 | 08.Shortlist, 07.Interest, 17.PrivacySafety, 14.Subscription, 18.Notification |
| [5. Connection](phase-5-connection.md) | Chat, contact unlock and meeting | 5 | 24 | 0 | 09.Chat, 17.PrivacySafety, 14.Subscription, 13.Crm, 18.Notification |
| [6. Outcome](phase-6-outcome.md) | Family discussion, relationship and marriage | 5 | 17 | 0 | 13.Crm, 02.Member, 20.Reporting, 18.Notification |
| [7. Cross-cutting Platform](phase-7-cross-cutting-platform.md) | Privacy & Safety \| Notifications \| Audit Log \| Tenant Isolation \| Subscription Feature Gates | 8 | 32 | 3 | 17.PrivacySafety, 18.Notification, 19.Admin, 10.Tenant, 14.Subscription, 01.Identity |

## Jira

Every story exists in the SCRUM project under its SDLC epic with the label `phase-<n>` (for example the Jira filter `labels = phase-1`). Implemented stories are moved to Done.
