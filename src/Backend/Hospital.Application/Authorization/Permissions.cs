namespace Hospital.Application.Authorization;

/// <summary>
/// Defines granular permission constants across Authentication, RBAC, Master Data, Employee, Patient, Doctor, Appointment, EMR, Laboratory, Pharmacy, Billing, Inventory, Reporting, and Notification domains.
/// Supports both singular and plural alias classes for API endpoint authorization policies.
/// </summary>
public static class Permissions
{
    public static class Authentication
    {
        public const string Read = "auth:read";
        public const string ManageSessions = "auth:manage-sessions";
        public const string RevokeTokens = "auth:revoke-tokens";
        public const string ResetPassword = "auth:reset-password";
    }

    public static class Rbac
    {
        public const string ReadRoles = "rbac:roles:read";
        public const string ManageRoles = "rbac:roles:manage";
        public const string AssignRoles = "rbac:roles:assign";
        public const string ReadPermissions = "rbac:permissions:read";
        public const string ManagePermissions = "rbac:permissions:manage";
        public const string ViewAudit = "rbac:audit:view";
    }

    public static class Roles
    {
        public const string Read = "rbac:roles:read";
        public const string Create = "rbac:roles:manage";
        public const string AssignPermission = "rbac:roles:assign";
        public const string ManageHierarchy = "rbac:roles:manage";
    }

    public static class Users
    {
        public const string Read = "employee:read";
        public const string Create = "employee:create";
        public const string Update = "employee:update";
        public const string Delete = "employee:delete";
        public const string Lock = "employee:update";
        public const string Unlock = "employee:update";
        public const string AssignRole = "rbac:roles:assign";
        public const string Audit = "employee:audit:view";
    }

    public static class MasterData
    {
        public const string Read = "masterdata:read";
        public const string Create = "masterdata:create";
        public const string Update = "masterdata:update";
        public const string Delete = "masterdata:delete";
        public const string ImportExport = "masterdata:import-export";
        public const string ViewAudit = "masterdata:audit:view";
    }

    public static class Organization
    {
        public const string Read = "masterdata:read";
        public const string Create = "masterdata:create";
        public const string Update = "masterdata:update";
        public const string Delete = "masterdata:delete";
        public const string DepartmentRead = "masterdata:read";
        public const string DepartmentCreate = "masterdata:create";
        public const string RoomRead = "masterdata:read";
        public const string BedRead = "masterdata:read";
    }

    public static class Employee
    {
        public const string Read = "employee:read";
        public const string Create = "employee:create";
        public const string Update = "employee:update";
        public const string Delete = "employee:delete";
        public const string ManageAssignments = "employee:manage-assignments";
        public const string ManageLicenses = "employee:manage-licenses";
        public const string ManageDocuments = "employee:manage-documents";
        public const string ViewAudit = "employee:audit:view";
    }

    public static class Patient
    {
        public const string Read = "patient:read";
        public const string Create = "patient:create";
        public const string Update = "patient:update";
        public const string Delete = "patient:delete";
        public const string ManageConsent = "patient:manage-consent";
        public const string Merge = "patient:merge";
        public const string ViewAudit = "patient:audit:view";
        public const string BreakGlass = "patient:read";
    }

    public static class Patients
    {
        public const string Read = "patient:read";
        public const string Create = "patient:create";
        public const string Update = "patient:update";
        public const string Delete = "patient:delete";
        public const string Merge = "patient:merge";
        public const string BreakGlass = "patient:read";
    }

    public static class Doctor
    {
        public const string Read = "doctor:read";
        public const string Create = "doctor:create";
        public const string Update = "doctor:update";
        public const string Delete = "doctor:delete";
        public const string ManagePrivileges = "doctor:manage-privileges";
        public const string ApprovePrivileges = "doctor:approve-privileges";
        public const string ManageCertifications = "doctor:manage-certifications";
        public const string ManageAssignments = "doctor:manage-assignments";
        public const string ViewAudit = "doctor:audit:view";
    }

    public static class Doctors
    {
        public const string Read = "doctor:read";
        public const string Create = "doctor:create";
        public const string Update = "doctor:update";
        public const string Delete = "doctor:delete";
        public const string AssignPrivilege = "doctor:manage-privileges";
    }

    public static class Appointment
    {
        public const string Read = "appointment:read";
        public const string Create = "appointment:create";
        public const string Update = "appointment:update";
        public const string Cancel = "appointment:cancel";
        public const string Reschedule = "appointment:reschedule";
        public const string CheckIn = "appointment:checkin";
        public const string Complete = "appointment:complete";
        public const string ManageSlots = "appointment:manage-slots";
        public const string ManageWaitingList = "appointment:manage-waiting-list";
        public const string ViewAudit = "appointment:audit:view";
    }

    public static class Appointments
    {
        public const string Read = "appointment:read";
        public const string Create = "appointment:create";
        public const string Update = "appointment:update";
        public const string Cancel = "appointment:cancel";
        public const string Reschedule = "appointment:reschedule";
        public const string CheckIn = "appointment:checkin";
        public const string Complete = "appointment:complete";
    }

    public static class EMR
    {
        public const string Read = "emr:read";
        public const string Create = "emr:create";
        public const string Update = "emr:update";
        public const string Finalize = "emr:finalize";
        public const string Sign = "emr:sign";
        public const string Amend = "emr:amend";
        public const string ViewHistorical = "emr:view-historical";
    }

    public static class Laboratory
    {
        public const string Read = "lab:read";
        public const string CollectSpecimen = "lab:collect-specimen";
        public const string EnterResults = "lab:enter-results";
        public const string VerifyResults = "lab:verify-results";
        public const string ApproveResults = "lab:approve-results";
        public const string PrintReport = "lab:print-report";
    }

    public static class Pharmacy
    {
        public const string Read = "pharmacy:read";
        public const string Verify = "pharmacy:verify";
        public const string Dispense = "pharmacy:dispense";
        public const string Handover = "pharmacy:handover";
        public const string Substitute = "pharmacy:substitute";
        public const string PrintLabel = "pharmacy:print-label";
    }

    public static class Billing
    {
        public const string Read = "billing:read";
        public const string GenerateInvoice = "billing:generate-invoice";
        public const string SubmitClaim = "billing:submit-claim";
        public const string RecordPayment = "billing:record-payment";
        public const string PrintReceipt = "billing:print-receipt";
        public const string WaiveDiscount = "billing:waive-discount";
    }

    public static class Inventory
    {
        public const string Read = "inventory:read";
        public const string ManageItems = "inventory:manage-items";
        public const string CreatePO = "inventory:create-po";
        public const string ApprovePO = "inventory:approve-po";
        public const string ReceiveGoods = "inventory:receive-goods";
        public const string TransferStock = "inventory:transfer-stock";
        public const string AdjustStock = "inventory:adjust-stock";
    }

    public static class Reporting
    {
        public const string Read = "reporting:read";
        public const string ClinicalKpis = "reporting:clinical-kpis";
        public const string OperationalKpis = "reporting:operational-kpis";
        public const string FinancialKpis = "reporting:financial-kpis";
        public const string SupplyChainKpis = "reporting:supply-chain-kpis";
        public const string ExportData = "reporting:export-data";
    }

    public static class Notification
    {
        public const string Read = "notification:read";
        public const string Send = "notification:send";
        public const string ManageTemplates = "notification:manage-templates";
        public const string RetryDlq = "notification:retry-dlq";
        public const string ReadIntegrations = "integration:read";
        public const string ManageAdapters = "integration:manage-adapters";
    }
}
