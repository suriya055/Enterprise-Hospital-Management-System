using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.Organization;

public sealed class Building : MasterEntity
{
    private Building()
    {
    }

    public Building(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class Floor : MasterEntity
{
    private Floor()
    {
    }

    public Floor(
        string code,
        string name,
        string description,
        Guid buildingId,
        int levelNumber = 0,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        BuildingId = buildingId;
        LevelNumber = levelNumber;
    }

    public Guid BuildingId { get; private set; }

    public int LevelNumber { get; private set; }
}

public sealed class Ward : MasterEntity
{
    private Ward()
    {
        WardType = "GENERAL";
    }

    public Ward(
        string code,
        string name,
        string description,
        Guid floorId,
        string wardType = "GENERAL",
        int totalBedCapacity = 0,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        FloorId = floorId;
        WardType = string.IsNullOrWhiteSpace(wardType) ? "GENERAL" : wardType.ToUpperInvariant();
        TotalBedCapacity = totalBedCapacity;
    }

    public Guid FloorId { get; private set; }

    public string WardType { get; private set; }

    public int TotalBedCapacity { get; private set; }
}

public sealed class Room : MasterEntity
{
    private Room()
    {
        RoomType = "STANDARD";
    }

    public Room(
        string code,
        string name,
        string description,
        Guid wardId,
        string roomType = "STANDARD",
        int bedCapacity = 1,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        WardId = wardId;
        RoomType = string.IsNullOrWhiteSpace(roomType) ? "STANDARD" : roomType.ToUpperInvariant();
        BedCapacity = bedCapacity;
    }

    public Guid WardId { get; private set; }

    public string RoomType { get; private set; }

    public int BedCapacity { get; private set; }
}

public sealed class Bed : MasterEntity
{
    private Bed()
    {
        BedStatus = "AVAILABLE";
    }

    public Bed(
        string code,
        string name,
        string description,
        Guid roomId,
        string bedStatus = "AVAILABLE",
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
        RoomId = roomId;
        BedStatus = string.IsNullOrWhiteSpace(bedStatus) ? "AVAILABLE" : bedStatus.ToUpperInvariant();
    }

    public Guid RoomId { get; private set; }

    public string BedStatus { get; private set; }

    public void UpdateStatus(string bedStatus, string? updatedBy = null)
    {
        BedStatus = string.IsNullOrWhiteSpace(bedStatus) ? "AVAILABLE" : bedStatus.ToUpperInvariant();
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;
    }
}
