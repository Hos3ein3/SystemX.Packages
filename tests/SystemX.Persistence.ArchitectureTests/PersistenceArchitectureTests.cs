using System;
using System.Reflection;
using NetArchTest.Rules;
using Xunit;

namespace SystemX.Persistence.ArchitectureTests;

public sealed class PersistenceArchitectureTests
{
    private static readonly Assembly PersistenceAssembly = SystemX.Persistence.AssemblyRef.Assembly;
    private static readonly Assembly EfCoreAssembly = SystemX.Persistence.EfCore.AssemblyRef.Assembly;

    [Fact]
    public void Persistence_ShouldNotReferenceEfCoreOrAnyProviderOrAspNet()
    {
        string[] forbidden =
        [
            "Microsoft.EntityFrameworkCore",
            "Microsoft.AspNetCore",
            "Microsoft.Data.SqlClient",
            "Npgsql",
            "Microsoft.Data.Sqlite",
            "MySql",
        ];

        TestResult result = Types.InAssembly(PersistenceAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void EfCore_ShouldNotReferenceDatabaseProvidersOrAspNet()
    {
        string[] forbiddenProviders =
        [
            "Microsoft.EntityFrameworkCore.SqlServer",
            "Microsoft.EntityFrameworkCore.Sqlite",
            "Npgsql.EntityFrameworkCore.PostgreSQL",
            "Pomelo.EntityFrameworkCore.MySql",
            "Microsoft.EntityFrameworkCore.Cosmos",
            "Microsoft.AspNetCore",
        ];

        AssemblyName[] referenced = EfCoreAssembly.GetReferencedAssemblies();
        foreach (string pkg in forbiddenProviders)
        {
            Assert.DoesNotContain(referenced, r => r.Name is not null && r.Name.StartsWith(pkg, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    public void SharedKernelAndApplication_ShouldNeverReferencePersistence()
    {
        Assembly sharedKernel = SystemX.SharedKernel.AssemblyRef.Assembly;
        Assembly application = SystemX.Application.AssemblyRef.Assembly;

        Assert.DoesNotContain(sharedKernel.GetReferencedAssemblies(), r => r.Name == PersistenceAssembly.GetName().Name);
        Assert.DoesNotContain(sharedKernel.GetReferencedAssemblies(), r => r.Name == EfCoreAssembly.GetName().Name);
        Assert.DoesNotContain(application.GetReferencedAssemblies(), r => r.Name == PersistenceAssembly.GetName().Name);
        Assert.DoesNotContain(application.GetReferencedAssemblies(), r => r.Name == EfCoreAssembly.GetName().Name);
    }
}
