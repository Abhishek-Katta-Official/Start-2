# 16 - Verification

**Group:** Trust & Platform
**Main entity:** `VerificationRequest`
**REST route:** `/api/verification`
**MCP tool prefix:** `verification_`

## Responsibility

Phone OTP, photo and government ID verification; verified badges.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md)

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Verification.Domain` | `Entities/`, `Enums/`, `Repositories/` (repository interfaces) | SharedKernel |
| `Matrimony.Verification.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Verification.DTOs` | `Responses/` (and later `Requests/`) returned to callers | none |
| `Matrimony.Verification.BusinessLogicServices` | `Interfaces/`, `Services/`, `Mappers/`, `VerificationBusinessLogicRegistration` | Domain, Models, DTOs |
| `Matrimony.Verification.Infrastructure` | `Persistence/VerificationDbContext` (schema `verification`, table `VerificationRequests`), `Persistence/Configurations/`, `Persistence/Migrations/`, `Repositories/` (EF Core, SQL Server), `VerificationInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Verification.Api` | `Endpoints/`, `VerificationApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Verification.Mcp` | `Tools/`, `VerificationMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

| Method | Route | Service method |
|--------|-------|----------------|
| GET | `/api/verification` | `ListAsync` |
| GET | `/api/verification/{id}` | `FindAsync` |
| POST | `/api/verification` | `CreateAsync` |
| GET | `/api/verification/statistics` | `CalculateStatisticsAsync` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `verification_list` | Yes | `ListAsync` |
| `verification_find` | Yes | `FindAsync` |
| `verification_create` | No | `CreateAsync` |
| `verification_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
