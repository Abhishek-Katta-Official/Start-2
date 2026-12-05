# Matrimony.SharedKernel

Primitives shared by every brick's Domain project. Only abstractions belong here, never business logic.

| File | Kind | Purpose |
|------|------|---------|
| `Entity.cs` | class | Base entity with `Id` and domain events. |
| `IDomainEvent.cs` | interface | Contract for domain events raised by entities. |
| `ITenantScoped.cs` | interface | Marks entities owned by a bureau tenant (tenant isolation). |
| `Matching/IMatchProfileSource.cs` | interface | Published profile snapshots for the Matching brick, implemented by the Profile brick. |
| `Matching/IMatchPreferenceSource.cs` | interface | Partner preference snapshots for the Matching brick, implemented by the Preferences brick. |
| `Matching/MatchProfileSnapshot.cs` | record | The profile fields the match engine filters and scores on. |
| `Matching/MatchPreferenceSnapshot.cs` | record | The partner preferences and Must Have markings the match engine applies. |
| `Matching/MustHaveCriteria.cs` | constants | Preference criteria a member can mark as Must Have. |
| `Shortlists/IShortlistEventSubscriber.cs` | interface | Receives Shortlist events after commit (the Shortlist brick's own notification subscriber; future Reporting). |
| `Shortlists/ShortlistEventEnvelope.cs` | record | A published Shortlist event: owner, list, item, candidate, actor and a payload without note text. |
| `Shortlists/ShortlistEventTypes.cs` | constants | Names of the Shortlist events (`CandidateAddedToShortlist`, `ShortlistReminderDue`, ...). |
