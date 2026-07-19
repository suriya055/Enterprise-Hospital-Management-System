using Hospital.Domain.Authorization;

namespace Hospital.Infrastructure.Authorization.Seed;

public static class SeedRoleProvider
{
    public static List<Role> GetRoles() =>
    [

        // Platform / System Roles (IsSystemRole = true)
        new("SUPER_ADMIN", "Super Administrator", "Full unrestricted platform control", isSystemRole: true),
        new("SYSTEM_ADMIN", "System Administrator", "Infrastructure and technical administration", isSystemRole: true),
        new("PLATFORM_AUDITOR", "Platform Auditor", "Global compliance and system audit access", isSystemRole: true),

        // Hospital Business Roles (IsSystemRole = false)
        new("HOSPITAL_ADMIN", "Hospital Administrator", "Hospital operational administrative management"),
        new("DOCTOR", "Doctor", "Clinical consultation, diagnosis, and treatment planning"),
        new("NURSE", "Nurse", "Patient care, vitals monitoring, and ward administration"),
        new("RECEPTIONIST", "Receptionist", "Patient registration and appointment booking"),
        new("PHARMACIST", "Pharmacist", "Medication dispensing and stock maintenance"),
        new("LAB_TECH", "Laboratory Technician", "Diagnostic lab testing and report entry"),
        new("RADIOLOGY_TECH", "Radiology Technician", "Medical imaging and radiology tests"),
        new("CASHIER", "Cashier", "Patient payment collection and billing receipts"),
        new("ACCOUNTANT", "Accountant", "Hospital financial accounting and ledgers"),
        new("INVENTORY_MGR", "Inventory Manager", "Medical supplies and hospital equipment stock"),
        new("MEDICAL_RECORDS_OFFICER", "Medical Records Officer", "Archival medical records and chart compliance"),
        new("FRONT_OFFICE_EXEC", "Front Office Executive", "Front desk reception and visitor management"),
        new("HR_MANAGER", "HR Manager", "Staff onboarding, roles, and shift scheduling"),
        new("READ_ONLY_AUDITOR", "Read Only Auditor", "Read-only access for internal/external hospital auditors"),
    ];
}
