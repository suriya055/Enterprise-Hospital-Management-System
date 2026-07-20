using Hospital.Domain.Employee;
using Hospital.Domain.Employee.Common;

namespace Hospital.Infrastructure.Employee.Seed;

public static class SeedEmployeeProvider
{
    public static List<Domain.Employee.Employee> GetSeedEmployees(Guid defaultDepartmentId, Guid defaultDesignationId)
    {
        var emp1 = new Domain.Employee.Employee(
            employeeNumber: "EMP-2026-0001",
            firstName: "Alexander",
            lastName: "Wright",
            middleName: "James",
            officialEmail: "alexander.wright@centralhospital.org",
            officialPhone: "+1-555-0101",
            primaryDepartmentId: defaultDepartmentId,
            designationId: defaultDesignationId,
            joinDate: DateTimeOffset.UtcNow.AddYears(-3));

        emp1.TransitionStatus(EmployeeStatus.Hired, "Hired for active employment.", "HR_SYSTEM");
        emp1.TransitionStatus(EmployeeStatus.Confirmed, "Completed 6-month probation period.", "HR_SYSTEM");
        emp1.AddLicense("MEDICAL", "MED-LIC-998812", "State Medical Board", DateTimeOffset.UtcNow.AddYears(-3), DateTimeOffset.UtcNow.AddYears(2), "HR_SYSTEM");

        var emp2 = new Domain.Employee.Employee(
            employeeNumber: "EMP-2026-0002",
            firstName: "Eleanor",
            lastName: "Vance",
            middleName: "Rose",
            officialEmail: "eleanor.vance@centralhospital.org",
            officialPhone: "+1-555-0102",
            primaryDepartmentId: defaultDepartmentId,
            designationId: defaultDesignationId,
            joinDate: DateTimeOffset.UtcNow.AddYears(-2));

        emp2.TransitionStatus(EmployeeStatus.Hired, "Hired for active employment.", "HR_SYSTEM");
        emp2.TransitionStatus(EmployeeStatus.Confirmed, "Confirmed staff member.", "HR_SYSTEM");
        emp2.AddLicense("NURSING", "NUR-LIC-774109", "State Nursing Board", DateTimeOffset.UtcNow.AddYears(-2), DateTimeOffset.UtcNow.AddYears(1), "HR_SYSTEM");

        return [emp1, emp2];
    }
}
