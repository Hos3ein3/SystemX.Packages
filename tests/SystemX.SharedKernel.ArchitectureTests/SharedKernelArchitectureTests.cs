using System;
using System.Linq;
using System.Reflection;
using NetArchTest.Rules;
using SystemX.SharedKernel.Auditing;
using SystemX.SharedKernel.Caching;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Idempotency;
using SystemX.SharedKernel.Locking;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Specifications;
using Xunit;

namespace SystemX.SharedKernel.ArchitectureTests;

public sealed class SharedKernelArchitectureTests
{
    private static readonly Assembly SharedKernelAssembly = AssemblyRef.Assembly;

    [Fact]
    public void SharedKernel_ShouldNotReferenceForbiddenPackages()
    {
        string[] forbidden =
        [
            "Microsoft.EntityFrameworkCore",
            "MongoDB",
            "Microsoft.AspNetCore",
            "MediatR",
            "FluentValidation",
            "MassTransit",
            "RabbitMQ",
            "Confluent.Kafka",
            "Azure.Messaging",
        ];

        TestResult result = Types.InAssembly(SharedKernelAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));

        AssemblyName[] referenced = SharedKernelAssembly.GetReferencedAssemblies();
        foreach (string pkg in forbidden)
        {
            Assert.DoesNotContain(referenced, r => r.Name is not null && r.Name.StartsWith(pkg, StringComparison.OrdinalIgnoreCase));
        }

        // Only Microsoft.Extensions.DependencyInjection.Abstractions / Options / Primitives are allowed among Microsoft.Extensions.*
        string[] allowedMicrosoftExtensions =
        [
            "Microsoft.Extensions.DependencyInjection.Abstractions",
            "Microsoft.Extensions.Options",
            "Microsoft.Extensions.Primitives",
        ];

        foreach (AssemblyName reference in referenced)
        {
            if (reference.Name is not null &&
                reference.Name.StartsWith("Microsoft.Extensions.", StringComparison.OrdinalIgnoreCase))
            {
                Assert.Contains(reference.Name, allowedMicrosoftExtensions);
            }
        }
    }

    [Fact]
    public void SharedKernel_ShouldNotContainInfrastructureImplementations()
    {
        Type[] contractInterfaces =
        [
            typeof(IOutboxStore),
            typeof(IInboxStore),
            typeof(IIdempotencyStore),
            typeof(IOutboxProcessor),
            typeof(IInboxProcessor),
            typeof(IIntegrationEventDispatcher),
            typeof(IAuditWriter),
            typeof(ICacheService),
            typeof(IDistributedLock),
            typeof(IUnitOfWork),
            typeof(ITransactionalUnitOfWork),
            typeof(IUnitOfWorkTransaction),
            typeof(IDomainEventCollector),
            typeof(ISpecificationEvaluator),
        ];

        Type[] genericContracts =
        [
            typeof(IRepository<>),
            typeof(IReadRepository<>),
        ];

        Type[] classes = SharedKernelAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract)
            .ToArray();

        foreach (Type cls in classes)
        {
            Type[] implemented = cls.GetInterfaces();
            foreach (Type contract in contractInterfaces)
            {
                Assert.False(contract.IsAssignableFrom(cls), $"{cls.Name} must not implement {contract.Name} in SharedKernel.");
            }

            foreach (Type genericContract in genericContracts)
            {
                Assert.DoesNotContain(
                    implemented,
                    i => i.IsGenericType && i.GetGenericTypeDefinition() == genericContract);
            }
        }
    }

    [Fact]
    public void CommandAndQueryHandlerInterfaces_ShouldResideInCqrsNamespace()
    {
        TestResult result = Types.InAssembly(SharedKernelAssembly)
            .That()
            .AreInterfaces()
            .And()
            .HaveNameStartingWith("ICommandHandler")
            .Or()
            .HaveNameStartingWith("IQueryHandler")
            .Should()
            .ResideInNamespace("SystemX.SharedKernel.Cqrs")
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void EventHandlerInterfaces_ShouldResideInEventsNamespace()
    {
        TestResult result = Types.InAssembly(SharedKernelAssembly)
            .That()
            .AreInterfaces()
            .And()
            .HaveNameStartingWith("IDomainEventHandler")
            .Or()
            .HaveNameStartingWith("IIntegrationEventHandler")
            .Should()
            .ResideInNamespace("SystemX.SharedKernel.Events")
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}
