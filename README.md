# SystemX.Packages

Modular .NET 11 (`net11.0`, C# 15) NuGet packages for DDD, CQRS, and clean architecture.

## Solution Layout

- `SystemX.Packages.slnx` — .NET solution file
- `Directory.Build.props` — shared build, SourceLink, deterministic build, and `BannedApiAnalyzers` settings
- `Directory.Packages.props` — central package management
- `src/SystemX.SharedKernel` — core DDD, CQRS, Result union, Specification, Guard, and Multi-Tenancy library
- `src/SystemX.Application` — CQRS dispatchers, transactional command handlers, FluentValidation integration, and Scrutor decorators
- `src/SystemX.Persistence` — provider-neutral persistence options, exception classification, seeding, and initialization contracts
- `src/SystemX.Persistence.EfCore` — EF Core `SystemXDbContext`, marker-driven interceptors, query filters, repositories, unit of work, and outbox/inbox/idempotency stores
- `tests/SystemX.SharedKernel.Tests` — xUnit unit tests for `SharedKernel`
- `tests/SystemX.SharedKernel.ArchitectureTests` — NetArchTest architecture boundary tests for `SharedKernel`
- `tests/SystemX.Application.Tests` — xUnit unit tests for `Application`
- `tests/SystemX.Application.ArchitectureTests` — NetArchTest architecture boundary tests for `Application`
- `tests/SystemX.Persistence.Tests` — xUnit unit tests for `Persistence`
- `tests/SystemX.Persistence.EfCore.Tests` — SQLite in-memory tests for `Persistence.EfCore`
- `tests/SystemX.Persistence.ArchitectureTests` — NetArchTest architecture boundary tests for `Persistence` and `Persistence.EfCore`
- `docs/` — feature documentation and coverage matrix

## Build & Test

```bash
dotnet restore
dotnet build
dotnet test
```

## Packages

- [`SystemX.SharedKernel`](src/SystemX.SharedKernel/README.md) (`0.3.0`) — [Documentation](docs/sharedkernel/index.md)
- [`SystemX.Application`](src/SystemX.Application/README.md) (`0.1.0`) — [Documentation](docs/application/index.md)
- [`SystemX.Persistence`](src/SystemX.Persistence/README.md) (`0.1.0`) — [Documentation](docs/persistence/index.md)
- [`SystemX.Persistence.EfCore`](src/SystemX.Persistence.EfCore/README.md) (`0.1.0`) — [Documentation](docs/persistence/index.md)
