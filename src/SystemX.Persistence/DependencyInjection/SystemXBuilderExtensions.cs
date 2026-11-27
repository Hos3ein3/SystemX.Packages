using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SystemX.Application.Exceptions;
using SystemX.Persistence.Exceptions;
using SystemX.Persistence.Options;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Guards;

namespace SystemX.Persistence.DependencyInjection;

/// <summary>
/// <see cref="ISystemXBuilder"/> registration extensions for <c>SystemX.Persistence</c>.
/// </summary>
public static class SystemXBuilderExtensions
{
    /// <summary>
    /// Registers provider-neutral SystemX persistence options, validation, exception classification, and error mapping.
    /// </summary>
    public static ISystemXBuilder AddPersistence(
        this ISystemXBuilder builder,
        Action<PersistenceOptions>? configure = null)
    {
        Guard.Against.Null(builder);

        if (!builder.TryBeginModule(SystemXModules.Persistence))
        {
            return builder;
        }

        IServiceCollection services = builder.Services;

        services.AddOptions<PersistenceOptions>();
        if (configure is not null)
        {
            builder.Configure(configure);
        }

        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<PersistenceOptions>, PersistenceOptionsValidator>());
        services.TryAddSingleton<IPersistenceExceptionClassifier, DefaultPersistenceExceptionClassifier>();
        services.TryAddEnumerable(
            ServiceDescriptor.Scoped<IExceptionToErrorMapper, PersistenceExceptionMapper>());

        return builder;
    }
}
