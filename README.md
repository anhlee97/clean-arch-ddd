# NotificationPlatform

Lightweight ABP-style clean architecture skeleton for an internal notification platform built on .NET 8.

## Solution structure

- `src/NotificationPlatform.Api`: public and admin HTTP endpoints.
- `src/NotificationPlatform.Worker`: outbox publisher + dispatch/recovery background workers.
- `src/NotificationPlatform.Domain`: entities and base domain abstractions.
- `src/NotificationPlatform.Application`: CQRS, use-cases, repository/UoW abstractions.
- `src/NotificationPlatform.Infrastructure`: EF Core Oracle, repositories, UoW, RabbitMQ, providers, security, current context implementations.
- `src/NotificationPlatform.Contracts`: integration event contracts.
- `tests/*`: minimal unit/integration placeholders.
- `database/oracle`: manual SQL scripts (no EF migrations).

## Local run

1. Provision Oracle and RabbitMQ.
2. Update `ConnectionStrings:Oracle` and `RabbitMq` settings in appsettings.
3. Execute scripts in order:
   - `database/oracle/001_create_tables.sql`
   - `database/oracle/002_create_indexes.sql`
   - `database/oracle/003_create_constraints.sql`
   - `database/oracle/004_seed_data.sql`
4. Start API (`NotificationPlatform.Api`) and Worker (`NotificationPlatform.Worker`).

## Notes

- EF Core migrations are intentionally not used.
- Outbox writes are in the same DB transaction as `SendRequest` creation.
- RabbitMQ queue names: `notification.dispatch`, `notification.recovery`, `notification.dead_letter`.
- Provider adapters are mock implementations only.
