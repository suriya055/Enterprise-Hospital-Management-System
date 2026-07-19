using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.MasterData.HumanResources;

public sealed class JobTitle : MasterEntity
{
    private JobTitle()
    {
    }

    public JobTitle(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class EmploymentType : MasterEntity
{
    private EmploymentType()
    {
    }

    public EmploymentType(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class StaffCategory : MasterEntity
{
    private StaffCategory()
    {
    }

    public StaffCategory(
        string code,
        string name,
        string description,
        int displayOrder = 0,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId)
    {
    }
}

public sealed class ShiftTemplate : MasterEntity
{
    private ShiftTemplate()
    {
        StartTime = new TimeSpan(8, 0, 0);
        EndTime = new TimeSpan(17, 0, 0);
    }

    public ShiftTemplate(
        string code,
        string name,
        string description,
        TimeSpan startTime,
        TimeSpan endTime,
        int displayOrder = 0,
        Guid? tenantId = null,
        DateTimeOffset? effectiveFrom = null,
        DateTimeOffset? effectiveTo = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId, effectiveFrom, effectiveTo)
    {
        StartTime = startTime;
        EndTime = endTime;
    }

    public TimeSpan StartTime { get; private set; }

    public TimeSpan EndTime { get; private set; }
}

public sealed class LeaveType : MasterEntity
{
    private LeaveType()
    {
    }

    public LeaveType(
        string code,
        string name,
        string description,
        int defaultPaidDaysPerYear = 14,
        int displayOrder = 0,
        Guid? tenantId = null,
        DateTimeOffset? effectiveFrom = null,
        DateTimeOffset? effectiveTo = null)
        : base(Guid.NewGuid(), code, name, description, displayOrder, tenantId, effectiveFrom, effectiveTo)
    {
        DefaultPaidDaysPerYear = defaultPaidDaysPerYear;
    }

    public int DefaultPaidDaysPerYear { get; private set; }
}
