using Hospital.Domain.Employee;
using Hospital.Domain.Employee.Common;
using Xunit;

namespace Hospital.UnitTests.Employee;

public class EmployeeAggregateTests
{
    [Fact]
    public void CreateEmployee_InitializesWithDraftStatusAndTimelineEvent()
    {
        // Arrange & Act
        var emp = new Domain.Employee.Employee(
            employeeNumber: "EMP-2026-1001",
            firstName: "Jonathan",
            lastName: "Miller",
            middleName: "David",
            officialEmail: "jonathan.miller@hospital.org",
            officialPhone: "+1-555-9000",
            primaryDepartmentId: Guid.NewGuid(),
            designationId: Guid.NewGuid(),
            joinDate: DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal("EMP-2026-1001", emp.EmployeeNumber);
        Assert.Equal("Jonathan David Miller", emp.FullName);
        Assert.Equal(EmployeeStatus.Draft, emp.Status);
        Assert.Null(emp.UserAccountId);
        Assert.Single(emp.TimelineEvents);
        Assert.Equal("EMPLOYEE_CREATED", emp.TimelineEvents.First().EventCode);
    }

    [Fact]
    public void TransitionStatus_ValidTransition_UpdatesStatusAndAddsTimelineEvent()
    {
        // Arrange
        var emp = new Domain.Employee.Employee(
            employeeNumber: "EMP-2026-1002",
            firstName: "Sarah",
            lastName: "Connor",
            middleName: null,
            officialEmail: "sarah.connor@hospital.org",
            officialPhone: "+1-555-9001",
            primaryDepartmentId: Guid.NewGuid(),
            designationId: Guid.NewGuid(),
            joinDate: DateTimeOffset.UtcNow);

        // Act
        emp.TransitionStatus(EmployeeStatus.Hired, "Hired via HR process", "HR_ADMIN");

        // Assert
        Assert.Equal(EmployeeStatus.Hired, emp.Status);
        Assert.Equal(2, emp.TimelineEvents.Count);
        Assert.Equal("STATUS_CHANGED", emp.TimelineEvents.Last().EventCode);
    }

    [Fact]
    public void TransitionStatus_InvalidTransition_ThrowsInvalidOperationException()
    {
        // Arrange
        var emp = new Domain.Employee.Employee(
            employeeNumber: "EMP-2026-1003",
            firstName: "Marcus",
            lastName: "Brody",
            middleName: null,
            officialEmail: "marcus.brody@hospital.org",
            officialPhone: "+1-555-9002",
            primaryDepartmentId: Guid.NewGuid(),
            designationId: Guid.NewGuid(),
            joinDate: DateTimeOffset.UtcNow);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => emp.TransitionStatus(EmployeeStatus.Retired, "Cannot jump from Draft to Retired"));
    }

    [Fact]
    public void LinkUserAccount_SetsUserAccountIdAndTimelineEvent()
    {
        // Arrange
        var emp = new Domain.Employee.Employee(
            employeeNumber: "EMP-2026-1004",
            firstName: "Rachel",
            lastName: "Green",
            middleName: null,
            officialEmail: "rachel.green@hospital.org",
            officialPhone: "+1-555-9003",
            primaryDepartmentId: Guid.NewGuid(),
            designationId: Guid.NewGuid(),
            joinDate: DateTimeOffset.UtcNow);
        Guid userAccountId = Guid.NewGuid();

        // Act
        emp.LinkUserAccount(userAccountId, "IT_ADMIN");

        // Assert
        Assert.Equal(userAccountId, emp.UserAccountId);
        Assert.Equal("USER_PROVISIONED", emp.TimelineEvents.Last().EventCode);
    }
}
