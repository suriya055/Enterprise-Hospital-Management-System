using Hospital.Domain.Employee.Common;
using Hospital.Domain.Employee.ValueObjects;
using Hospital.Domain.MasterData.Common;

namespace Hospital.Domain.Employee;

public sealed class Employee : MasterEntity
{
    private readonly List<EmployeeAssignment> assignments = [];
    private readonly List<EmployeeLicense> licenses = [];
    private readonly List<EmployeeDocument> documents = [];
    private readonly List<EmployeeTimelineEvent> timelineEvents = [];

    private Employee()
    {
        EmployeeNumber = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        Status = EmployeeStatus.Draft;
    }

    public Employee(
        string employeeNumber,
        string firstName,
        string lastName,
        string? middleName,
        string? officialEmail,
        string? officialPhone,
        Guid primaryDepartmentId,
        Guid designationId,
        DateTimeOffset joinDate,
        Guid? tenantId = null)
        : base(Guid.NewGuid(), employeeNumber, $"{firstName} {lastName}".Trim(), "Employee Record", 0, tenantId)
    {
        EmployeeNumber = string.IsNullOrWhiteSpace(employeeNumber) ? throw new ArgumentException("Employee number cannot be empty.", nameof(employeeNumber)) : employeeNumber.Trim().ToUpperInvariant();
        FirstName = string.IsNullOrWhiteSpace(firstName) ? throw new ArgumentException("First name cannot be empty.", nameof(firstName)) : firstName.Trim();
        LastName = string.IsNullOrWhiteSpace(lastName) ? throw new ArgumentException("Last name cannot be empty.", nameof(lastName)) : lastName.Trim();
        MiddleName = middleName?.Trim();
        OfficialEmail = officialEmail?.Trim();
        OfficialPhone = officialPhone?.Trim();
        PrimaryDepartmentId = primaryDepartmentId;
        DesignationId = designationId;
        JoinDate = joinDate;
        Status = EmployeeStatus.Draft;

        AddTimelineEvent("EMPLOYEE_CREATED", $"Employee record for {FirstName} {LastName} created in Draft status.");
    }

    public string EmployeeNumber { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string? MiddleName { get; private set; }

    public string FullName => string.IsNullOrWhiteSpace(MiddleName) ? $"{FirstName} {LastName}" : $"{FirstName} {MiddleName} {LastName}";

    public string? OfficialEmail { get; private set; }

    public string? OfficialPhone { get; private set; }

    public string? PersonalEmail { get; private set; }

    public string? PersonalPhone { get; private set; }

    public Guid PrimaryDepartmentId { get; private set; }

    public Guid DesignationId { get; private set; }

    public Guid? ManagerId { get; private set; }

    public Guid? UserAccountId { get; private set; }

    public EmployeeStatus Status { get; private set; }

    public DateTimeOffset JoinDate { get; private set; }

    public DateTimeOffset? ConfirmationDate { get; private set; }

    public DateTimeOffset? TerminationDate { get; private set; }

    public string? PhotoUrl { get; private set; }

    public IReadOnlyCollection<EmployeeAssignment> Assignments => assignments.AsReadOnly();

    public IReadOnlyCollection<EmployeeLicense> Licenses => licenses.AsReadOnly();

    public IReadOnlyCollection<EmployeeDocument> Documents => documents.AsReadOnly();

    public IReadOnlyCollection<EmployeeTimelineEvent> TimelineEvents => timelineEvents.AsReadOnly();

    public void TransitionStatus(EmployeeStatus newStatus, string? reason = null, string? updatedBy = null)
    {
        EmployeeStatusStateMachine.ValidateTransition(Status, newStatus);
        EmployeeStatus oldStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent("STATUS_CHANGED", $"Status changed from {oldStatus} to {newStatus}. Reason: {reason ?? "N/A"}", updatedBy);
    }

    public void LinkUserAccount(Guid userAccountId, string? updatedBy = null)
    {
        UserAccountId = userAccountId;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent("USER_PROVISIONED", $"Linked UserAccount identity {userAccountId}.", updatedBy);
    }

    public void UnlinkUserAccount(string? updatedBy = null)
    {
        UserAccountId = null;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;

        AddTimelineEvent("USER_UNLINKED", "Unlinked UserAccount identity.", updatedBy);
    }

    public void AssignManager(Guid? managerId, string? updatedBy = null)
    {
        if (managerId == Id)
        {
            throw new InvalidOperationException("An employee cannot be their own manager.");
        }

        ManagerId = managerId;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = updatedBy;
        Version++;
    }

    public void AddAssignment(Guid departmentId, string? departmentName, Guid? managerId, string? reason, DateTimeOffset effectiveFrom, string? createdBy = null)
    {
        PrimaryDepartmentId = departmentId;
        ManagerId = managerId;

        var assignment = new EmployeeAssignment(Id, departmentId, departmentName, managerId, reason, effectiveFrom);
        assignments.Add(assignment);

        AddTimelineEvent("DEPARTMENT_TRANSFERRED", $"Transferred to department '{departmentName ?? departmentId.ToString()}'. Reason: {reason ?? "N/A"}", createdBy);
    }

    public void AddLicense(string licenseType, string licenseNumber, string governingBoard, DateTimeOffset issueDate, DateTimeOffset expiryDate, string? createdBy = null)
    {
        var license = new EmployeeLicense(Id, licenseType, licenseNumber, governingBoard, issueDate, expiryDate);
        licenses.Add(license);

        AddTimelineEvent("LICENSE_ADDED", $"Registered {licenseType} License #{licenseNumber} expiring {expiryDate:yyyy-MM-dd}.", createdBy);
    }

    public void AddDocument(string documentType, string fileName, string fileStorageKey, long fileSizeBytes, DateTimeOffset? expiryDate = null, string? uploadedBy = null)
    {
        var doc = new EmployeeDocument(Id, documentType, fileName, fileStorageKey, fileSizeBytes, expiryDate, uploadedBy);
        documents.Add(doc);

        AddTimelineEvent("DOCUMENT_UPLOADED", $"Uploaded document '{fileName}' ({documentType}).", uploadedBy);
    }

    public void AddTimelineEvent(string eventCode, string description, string? performedBy = null)
    {
        timelineEvents.Add(new EmployeeTimelineEvent(Id, eventCode, description, performedBy));
    }
}
