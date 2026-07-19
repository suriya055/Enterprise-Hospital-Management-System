namespace Hospital.Infrastructure.Configuration;

public sealed class HangfireOptions
{
    public const string SectionName = "Hangfire";

    public bool Enabled { get; init; } = true;

    public string DashboardPath { get; init; } = "/hangfire";
}
