# SystemX.Packages

Modular .NET 11 (`net11.0`, C# 15) NuGet packages for DDD, CQRS, and clean architecture.

## Solution Layout

- `SystemX.Packages.slnx` — .NET solution file
- `Directory.Build.props` — shared build, SourceLink, deterministic build, and `BannedApiAnalyzers` settings
- `Directory.Packages.props` — central package management
- `src/SystemX.SharedKernel` — core DDD, CQRS, Result union, Specification, Guard, and Multi-Tenancy library
- `tests/SystemX.SharedKernel.Tests` — xUnit unit tests
- `tests/SystemX.SharedKernel.ArchitectureTests` — NetArchTest architecture boundary tests
- `docs/` — feature documentation and coverage matrix

## Build & Test

```bash
dotnet restore
dotnet build
dotnet test
```

## Packages

- [`SystemX.SharedKernel`](src/SystemX.SharedKernel/README.md) (`0.1.0`) — [Documentation](docs/sharedkernel/index.md)
