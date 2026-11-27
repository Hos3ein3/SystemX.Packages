using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using NetArchTest.Rules;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Repositories;
using Xunit;

namespace SystemX.Application.ArchitectureTests;

public sealed class ApplicationArchitectureTests
{
    private static readonly Assembly ApplicationAssembly = AssemblyRef.Assembly;

    [Fact]
    public void Application_ShouldNotReferenceForbiddenPackages()
    {
        string[] forbidden =
        [
            "Microsoft.EntityFrameworkCore",
            "MongoDB",
            "Microsoft.AspNetCore",
            "MediatR",
            "AutoMapper",
            "MassTransit",
            "RabbitMQ",
            "Confluent.Kafka",
            "Azure.Messaging",
        ];

        TestResult result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));

        AssemblyName[] referenced = ApplicationAssembly.GetReferencedAssemblies();
        foreach (string pkg in forbidden)
        {
            Assert.DoesNotContain(referenced, r => r.Name is not null && r.Name.StartsWith(pkg, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    public void QueryHandlers_ShouldNotDependOnWriteOrOutboxContracts()
    {
        Type[] forbiddenWriteContracts =
        [
            typeof(IUnitOfWork),
            typeof(ITransactionalUnitOfWork),
            typeof(IOutboxStore),
        ];

        Type[] queryHandlerTypes = ApplicationAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces().Any(
                i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>)))
            .ToArray();

        foreach (Type handlerType in queryHandlerTypes)
        {
            ConstructorInfo[] ctors = handlerType.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (ConstructorInfo ctor in ctors)
            {
                foreach (ParameterInfo param in ctor.GetParameters())
                {
                    foreach (Type forbidden in forbiddenWriteContracts)
                    {
                        Assert.False(
                            forbidden.IsAssignableFrom(param.ParameterType),
                            $"{handlerType.Name} must not depend on {forbidden.Name}.");
                    }
                }
            }
        }
    }

    [Fact]
    public void Application_ShouldNotExposePublicExtensionMethodsOnIServiceCollection()
    {
        MethodInfo[] invalidExtensions = ApplicationAssembly.GetTypes()
            .Where(t => t.IsPublic && t.IsAbstract && t.IsSealed)
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Where(m => m.IsDefined(typeof(ExtensionAttribute), false) &&
                        m.GetParameters().Length > 0 &&
                        m.GetParameters()[0].ParameterType == typeof(IServiceCollection))
            .ToArray();

        Assert.Empty(invalidExtensions);
    }
}
