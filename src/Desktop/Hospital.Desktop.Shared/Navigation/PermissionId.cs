namespace Hospital.Desktop.Shared.Navigation;

/// <summary>
/// Strongly-typed permission identifiers for RBAC sidebar menu filtering.
/// </summary>
public enum PermissionId
{
    PatientRead,
    PatientWrite,
    DoctorRead,
    DoctorWrite,
    AppointmentRead,
    AppointmentWrite,
    EmrRead,
    EmrWrite,
    BillingRead,
    BillingWrite,
    PharmacyRead,
    PharmacyWrite,
    LaboratoryRead,
    LaboratoryWrite,
    InventoryRead,
    InventoryWrite,
    EmployeeRead,
    EmployeeWrite,
    MasterDataRead,
    MasterDataWrite,
    OperationsRead,
    OperationsWrite,
    RbacAdmin,
    NotificationRead
}
