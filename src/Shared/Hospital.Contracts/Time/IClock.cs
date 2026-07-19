namespace Hospital.Contracts.Time;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
