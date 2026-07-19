namespace Hospital.Domain.Employee;

public sealed class EmployeeAssignment
{
    private EmployeeAssignment()
    {
    }

    public EmployeeAssignment(
        Guid employeeId,
        Guid departmentId,
        string? departmentName,
        Guid? managerId,
        string? reason,
        DateTimeOffset effectiveFrom)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        DepartmentId = departmentId;
        DepartmentName = departmentName?.Trim();
        ManagerId = managerId;
        Reason = reason?.Trim();
        EffectiveFrom = effectiveFrom;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public string? DepartmentName { get; private set; }

    public Guid? ManagerId { get; private set; }

    public string? Reason { get; private set; }

    public DateTimeOffset EffectiveFrom { get; private set; }

    public DateTimeOffset? EffectiveTo { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public void CloseAssignment(DateTimeOffset effectiveTo)
    {
        EffectiveTo = effectiveTo;
    }
}

public sealed class EmployeeLicense
{
    private EmployeeLicense()
    {
        LicenseType = string.Empty;
        LicenseNumber = string.Empty;
        GoverningBoard = string.Empty;
    }

    public EmployeeLicense(
        Guid employeeId,
        string licenseType,
        string licenseNumber,
        string governingBoard,
        DateTimeOffset issueDate,
        DateTimeOffset expiryDate)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        LicenseType = licenseType?.Trim() ?? string.Empty;
        LicenseNumber = licenseNumber?.Trim() ?? string.Empty;
        GoverningBoard = governingBoard?.Trim() ?? string.Empty;
        IssueDate = issueDate;
        ExpiryDate = expiryDate;
        IsVerified = false;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public string LicenseType { get; private set; }

    public string LicenseNumber { get; private set; }

    public string GoverningBoard { get; private set; }

    public DateTimeOffset IssueDate { get; private set; }

    public DateTimeOffset ExpiryDate { get; private set; }

    public bool IsVerified { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public bool IsExpired => DateTimeOffset.UtcNow > ExpiryDate;

    public void VerifyLicense()
    {
        IsVerified = true;
    }
}

public sealed class EmployeeDocument
{
    private EmployeeDocument()
    {
        DocumentType = string.Empty;
        FileName = string.Empty;
        FileStorageKey = string.Empty;
        UploadedBy = "SYSTEM";
    }

    public EmployeeDocument(
        Guid employeeId,
        string documentType,
        string fileName,
        string fileStorageKey,
        long fileSizeBytes,
        DateTimeOffset? expiryDate = null,
        string? uploadedBy = null)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        DocumentType = documentType?.Trim() ?? "GENERAL";
        FileName = fileName?.Trim() ?? string.Empty;
        FileStorageKey = fileStorageKey?.Trim() ?? string.Empty;
        FileSizeBytes = fileSizeBytes;
        ExpiryDate = expiryDate;
        UploadedBy = uploadedBy?.Trim() ?? "SYSTEM";
        Version = 1;
        UploadedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public string DocumentType { get; private set; }

    public string FileName { get; private set; }

    public string FileStorageKey { get; private set; }

    public long FileSizeBytes { get; private set; }

    public DateTimeOffset? ExpiryDate { get; private set; }

    public string UploadedBy { get; private set; }

    public int Version { get; private set; }

    public DateTimeOffset UploadedAt { get; private set; }
}

public sealed class EmployeeTimelineEvent
{
    private EmployeeTimelineEvent()
    {
        EventCode = string.Empty;
        Description = string.Empty;
        PerformedBy = "SYSTEM";
    }

    public EmployeeTimelineEvent(
        Guid employeeId,
        string eventCode,
        string description,
        string? performedBy = null)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        EventCode = eventCode?.Trim() ?? "EVENT";
        Description = description?.Trim() ?? string.Empty;
        PerformedBy = performedBy?.Trim() ?? "SYSTEM";
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid EmployeeId { get; private set; }

    public string EventCode { get; private set; }

    public string Description { get; private set; }

    public string PerformedBy { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }
}

public sealed class AuditEmployeeChange
{
    private AuditEmployeeChange()
    {
        EntityType = string.Empty;
        FieldName = string.Empty;
        ChangedBy = string.Empty;
    }

    public AuditEmployeeChange(
        string entityType,
        Guid entityId,
        string fieldName,
        string? oldValue,
        string? newValue,
        string changedBy,
        string? reason = null,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EntityType = entityType?.Trim() ?? "Employee";
        EntityId = entityId;
        FieldName = fieldName?.Trim() ?? string.Empty;
        OldValue = oldValue;
        NewValue = newValue;
        ChangedBy = changedBy?.Trim() ?? "SYSTEM";
        Reason = reason?.Trim();
        TenantId = tenantId;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EntityType { get; private set; }

    public Guid EntityId { get; private set; }

    public string FieldName { get; private set; }

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; }

    public string? Reason { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset ChangedAt { get; private set; }
}

public sealed class EmployeeOutboxMessage
{
    private EmployeeOutboxMessage()
    {
        EventType = string.Empty;
        PayloadJson = string.Empty;
    }

    public EmployeeOutboxMessage(
        string eventType,
        string payloadJson,
        Guid? tenantId = null)
    {
        Id = Guid.NewGuid();
        EventType = eventType?.Trim() ?? "EMPLOYEE_EVENT";
        PayloadJson = payloadJson;
        TenantId = tenantId;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string EventType { get; private set; }

    public string PayloadJson { get; private set; }

    public Guid? TenantId { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }
}
