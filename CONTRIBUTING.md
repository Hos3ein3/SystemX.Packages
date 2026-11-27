# Contributing to SystemX.Packages

Thank you for your interest in contributing to `SystemX.Packages`!

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download) (pinned in `global.json`)

## Building and Testing

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet pack -c Release
```

## Coding Rules

1. **One public type per file**: The file name must match the type name (`FooOfT.cs` for generic counterparts when a non-generic `Foo.cs` exists).
2. **XML documentation**: All public types and members must have XML doc comments (`TreatWarningsAsErrors` is enabled).
3. **Time abstraction**: Never call `DateTime.Now`, `DateTime.UtcNow`, `DateTime.Today`, `DateTimeOffset.Now`, or `DateTimeOffset.UtcNow`. Always inject `IClock` (enforced by `BannedSymbols.txt`).
4. **SharedKernel purity**: `SystemX.SharedKernel` must never reference EF Core, MongoDB, ASP.NET, MediatR, FluentValidation, or any message broker, and must not contain infrastructure implementations (verified by `SystemX.SharedKernel.ArchitectureTests`).
5. **Tests & Docs**: Every new feature must include unit tests and documentation under `docs/`.

## Pull Requests

1. Fork the repository and create a feature branch.
2. Ensure `dotnet build -c Release` and `dotnet test -c Release` pass with 0 warnings and 0 failures.
3. Update `CHANGELOG.md` under an `## [Unreleased]` section if applicable.
4. Open a pull request describing the change and why it belongs in the package.
