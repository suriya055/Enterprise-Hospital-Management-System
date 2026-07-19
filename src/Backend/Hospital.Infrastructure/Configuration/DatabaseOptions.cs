namespace Hospital.Infrastructure.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public string Provider { get; init; } = "PostgreSql";

    public string ConnectionString { get; init; } = string.Empty;

    public bool ApplyMigrationsOnStartup { get; init; }
}
