# Matrimony.SharedKernel

Building blocks shared by every module. Keep this small: only abstractions and primitives belong here, never business logic.

| Type | Purpose |
|------|---------|
| `IModule` | Contract each brick implements so the host can register services and map endpoints. |
| `Entity` | Base entity with `Id` and domain events. |
| `IDomainEvent` | Marker for domain events raised by entities. |
| `ITenantScoped` | Marks entities that belong to a bureau tenant (tenant isolation). |
