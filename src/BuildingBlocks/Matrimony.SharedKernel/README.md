# Matrimony.SharedKernel

Primitives shared by every brick's Domain project. Only abstractions belong here, never business logic.

| File | Kind | Purpose |
|------|------|---------|
| `Entity.cs` | class | Base entity with `Id` and domain events. |
| `IDomainEvent.cs` | interface | Contract for domain events raised by entities. |
| `ITenantScoped.cs` | interface | Marks entities owned by a bureau tenant (tenant isolation). |
