using Hospital.Domain.Authorization;

namespace Hospital.Infrastructure.Authorization.Seed;

public static class SeedCategoryProvider
{
    public static List<PermissionCategory> GetCategories() =>
    [
        new("CAT_AUTH", "Authentication", "Authentication and session management", 1),
        new("CAT_USERS", "Users", "Hospital staff account management", 2),
        new("CAT_ROLES", "Roles & Access Control", "Role-Based Access Control configuration", 3),
        new("CAT_PATIENTS", "Patients", "Patient demographics and records", 4),
        new("CAT_DOCTORS", "Doctors", "Doctor profiles and schedules", 5),
        new("CAT_APPOINTMENTS", "Appointments", "Outpatient appointment scheduling", 6),
        new("CAT_OPD", "Outpatient Department", "OPD consultations and prescriptions", 7),
        new("CAT_IPD", "Inpatient Department", "IPD admissions, bed allocation, and discharge", 8),
        new("CAT_LAB", "Laboratory", "Diagnostic lab tests and results", 9),
        new("CAT_PHARMACY", "Pharmacy", "Medication dispensing and inventory", 10),
        new("CAT_BILLING", "Billing & Financials", "Invoices, payments, and refunds", 11),
        new("CAT_INVENTORY", "Inventory & Supplies", "Medical equipment and supply management", 12),
        new("CAT_REPORTS", "Reports & Analytics", "Clinical and operational reporting", 13),
        new("CAT_ADMIN", "Administration", "System settings and tenant maintenance", 14),
        new("CAT_SETTINGS", "Settings", "Hospital operational parameters", 15),
        new("CAT_AUDIT", "Audit Logs", "System audit trails and forensic logs", 16),
        new("CAT_DASHBOARD", "Dashboards", "Role-based summary dashboards", 17),
    ];
}
