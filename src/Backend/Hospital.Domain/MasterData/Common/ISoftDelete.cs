namespace Hospital.Domain.MasterData.Common;

public interface ISoftDelete
{
    bool IsDeleted { get; }

    DateTimeOffset? DeletedAt { get; }

    string? DeletedBy { get; }

    void MarkAsDeleted(string deletedBy);
}
