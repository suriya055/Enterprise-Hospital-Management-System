namespace Hospital.Infrastructure.Configuration;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public string Configuration { get; init; } = "localhost:6379";

    public bool Enabled { get; init; } = true;
}
