using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using SystemX.Application.Errors;
using SystemX.Application.Security;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Diagnostics;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Tenancy;

namespace SystemX.Application.Decorators;

internal static partial class DecoratorHelpers
{
    internal static readonly Counter<long> HandlerCounter =
        SystemXDiagnostics.Meter.CreateCounter<long>("systemx.application.handlers.count");

    internal static readonly Histogram<double> HandlerDurationMs =
        SystemXDiagnostics.Meter.CreateHistogram<double>("systemx.application.handlers.duration_ms");

    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "Handled {RequestName} in {DurationMs:F2} ms with outcome {Outcome}")]
    internal static partial void LogOutcome(ILogger logger, string requestName, double durationMs, string outcome);

    [LoggerMessage(
        EventId = 1002,
        Level = LogLevel.Debug,
        Message = "Executing {RequestName} (PersonalData={IsPersonalData})")]
    internal static partial void LogStart(ILogger logger, string requestName, bool isPersonalData);

    internal static string FormatOutcome(Result result)
        => result.IsSuccess ? "Success" : string.Join(",", result.GetErrors().Select(e => e.Code));

    internal static string FormatOutcome<T>(Result<T> result)
        => result.IsSuccess ? "Success" : string.Join(",", result.GetErrors().Select(e => e.Code));

    internal static bool IsPersonalData<TRequest>()
        => typeof(IPersonalData).IsAssignableFrom(typeof(TRequest));

    internal static Error? CheckAuthorization<TRequest>(ICurrentUser currentUser)
    {
        RequirePermissionAttribute[] attributes = typeof(TRequest)
            .GetCustomAttributes<RequirePermissionAttribute>(inherit: true)
            .ToArray();

        if (attributes.Length == 0)
        {
            return null;
        }

        if (!currentUser.IsAuthenticated)
        {
            return ApplicationErrors.Unauthenticated();
        }

        foreach (RequirePermissionAttribute attr in attributes)
        {
            if (!currentUser.HasPermission(attr.Permission))
            {
                return ApplicationErrors.MissingPermission(attr.Permission);
            }
        }

        return null;
    }

    internal static Activity? StartActivity(string requestName, ITenantProvider tenantProvider, ICorrelationContext correlationContext)
    {
        Activity? activity = SystemXDiagnostics.ActivitySource.StartActivity(requestName);
        if (activity is not null)
        {
            activity.SetTag(SystemXDiagnostics.MessageTypeTag, requestName);
            if (tenantProvider.HasTenant && tenantProvider.Current is not null)
            {
                activity.SetTag(SystemXDiagnostics.TenantIdTag, tenantProvider.Current.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(correlationContext.CorrelationId))
            {
                activity.SetTag(SystemXDiagnostics.CorrelationIdTag, correlationContext.CorrelationId);
            }
        }

        return activity;
    }

    internal static void RecordMetrics(string requestName, bool success, double durationMs)
    {
        TagList tags = new()
        {
            { SystemXDiagnostics.MessageTypeTag, requestName },
            { "outcome", success ? "success" : "failure" },
        };

        HandlerCounter.Add(1, tags);
        HandlerDurationMs.Record(durationMs, tags);
    }

    internal static string ComputeRequestHash<TRequest>(TRequest request, IMessageSerializer serializer)
    {
        string serialized = serializer.Serialize(request);
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(serialized));
        return Convert.ToHexString(hash);
    }
}
