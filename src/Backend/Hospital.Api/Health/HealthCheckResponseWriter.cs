using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Hospital.Api.Health;

public static class HealthCheckResponseWriter
{
    public static Task WriteResponse(HttpContext context, HealthReport result)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(result);

        context.Response.ContentType = "application/json";

        var response = new
        {
            Status = result.Status.ToString(),
            TotalDurationMs = result.TotalDuration.TotalMilliseconds,
            Entries = result.Entries.Select(e => new
            {
                Component = e.Key,
                Status = e.Value.Status.ToString(),
                Description = e.Value.Description,
                DurationMs = e.Value.Duration.TotalMilliseconds,
                Exception = e.Value.Exception?.Message,
            }),
            Timestamp = DateTimeOffset.UtcNow,
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
