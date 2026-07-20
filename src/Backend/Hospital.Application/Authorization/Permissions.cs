namespace Hospital.Application.Authorization;

/// <summary>
/// Defines granular permission constants across Authentication, RBAC, Master Data, Employee, Patient, Doctor, Appointment, EMR, Laboratory, Pharmacy, Billing, Inventory, Reporting, and Notification domains.
/// Standardized to uppercase SNAKE_CASE to align with Domain Value Object (PermissionCode) validation.
/// </summary>
public static class Permissions
{
    public static class Authentication
    {
        public const string Read = "AUTH_READ";
        public const string ManageSessions = "AUTH_MANAGE_SESSIONS";
        public const string RevokeTokens = "AUTH_REVOKE_TOKENS";
        public const string ResetPassword = "AUTH_RESET_PASSWORD";
    }

    public static class Rbac
    {
        public const string ReadRoles = "RBAC_ROLES_READ";
        public const string ManageRoles = "RBAC_ROLES_MANAGE";
        public const string AssignRoles = "RBAC_ROLES_ASSIGN";
        public const string ReadPermissions = "RBAC_PERMISSIONS_READ";
        public const string ManagePermissions = "RBAC_PERMISSIONS_MANAGE";
        public const string ViewAudit = "RBAC_AUDIT_VIEW";
    }

    public static class Roles
    {
        public const string Read = "RBAC_ROLES_READ";
        public const string Create = "RBAC_ROLES_MANAGE";
        public const string AssignPermission = "RBAC_ROLES_ASSIGN";
        public const string ManageHierarchy = "RBAC_ROLES_MANAGE";
    }

    public static class Users
    {
        public const string Read = "EMPLOYEE_READ";
        public const string Create = "EMPLOYEE_CREATE";
        public const string Update = "EMPLOYEE_UPDATE";
        public const string Delete = "EMPLOYEE_DELETE";
        public const string Lock = "EMPLOYEE_UPDATE";
        public const string Unlock = "EMPLOYEE_UPDATE";
        public const string AssignRole = "RBAC_ROLES_ASSIGN";
        public const string Audit = "EMPLOYEE_AUDIT_VIEW";
    }

    public static class MasterData
    {
        public const string Read = "MASTERDATA_READ";
        public const string Create = "MASTERDATA_CREATE";
        public const string Update = "MASTERDATA_UPDATE";
        public const string Delete = "MASTERDATA_DELETE";
        public const string ImportExport = "MASTERDATA_IMPORT_EXPORT";
        public const string ViewAudit = "MASTERDATA_AUDIT_VIEW";
    }

    public static class Organization
    {
        public const string Read = "MASTERDATA_READ";
        public const string Create = "MASTERDATA_CREATE";
        public const string Update = "MASTERDATA_UPDATE";
        public const string Delete = "MASTERDATA_DELETE";
        public const string DepartmentRead = "MASTERDATA_READ";
        public const string DepartmentCreate = "MASTERDATA_CREATE";
        public const string RoomRead = "MASTERDATA_READ";
        public const string BedRead = "MASTERDATA_READ";
    }

    public static class Employee
    {
        public const string Read = "EMPLOYEE_READ";
        public const string Create = "EMPLOYEE_CREATE";
        public const string Update = "EMPLOYEE_UPDATE";
        public const string Delete = "EMPLOYEE_DELETE";
        public const string ManageAssignments = "EMPLOYEE_MANAGE_ASSIGNMENTS";
        public const string ManageLicenses = "EMPLOYEE_MANAGE_LICENSES";
        public const string ManageDocuments = "EMPLOYEE_MANAGE_DOCUMENTS";
        public const string ViewAudit = "EMPLOYEE_AUDIT_VIEW";
    }

    public static class Patient
    {
        public const string Read = "PATIENT_READ";
        public const string Create = "PATIENT_CREATE";
        public const string Update = "PATIENT_UPDATE";
        public const string Delete = "PATIENT_DELETE";
        public const string ManageConsent = "PATIENT_MANAGE_CONSENT";
        public const string Merge = "PATIENT_MERGE";
        public const string ViewAudit = "PATIENT_AUDIT_VIEW";
        public const string BreakGlass = "PATIENT_READ";
    }

    public static class Patients
    {
        public const string Read = "PATIENT_READ";
        public const string Create = "PATIENT_CREATE";
        public const string Update = "PATIENT_UPDATE";
        public const string Delete = "PATIENT_DELETE";
        public const string Merge = "PATIENT_MERGE";
        public const string BreakGlass = "PATIENT_READ";
    }

    public static class Doctor
    {
        public const string Read = "DOCTOR_READ";
        public const string Create = "DOCTOR_CREATE";
        public const string Update = "DOCTOR_UPDATE";
        public const string Delete = "DOCTOR_DELETE";
        public const string ManagePrivileges = "DOCTOR_MANAGE_PRIVILEGES";
        public const string ApprovePrivileges = "DOCTOR_APPROVE_PRIVILEGES";
        public const string ManageCertifications = "DOCTOR_MANAGE_CERTIFICATIONS";
        public const string ManageAssignments = "DOCTOR_MANAGE_ASSIGNMENTS";
        public const string ViewAudit = "DOCTOR_AUDIT_VIEW";
    }

    public static class Doctors
    {
        public const string Read = "DOCTOR_READ";
        public const string Create = "DOCTOR_CREATE";
        public const string Update = "DOCTOR_UPDATE";
        public const string Delete = "DOCTOR_DELETE";
        public const string AssignPrivilege = "DOCTOR_MANAGE_PRIVILEGES";
    }

    public static class Appointment
    {
        public const string Read = "APPOINTMENT_READ";
        public const string Create = "APPOINTMENT_CREATE";
        public const string Update = "APPOINTMENT_UPDATE";
        public const string Cancel = "APPOINTMENT_CANCEL";
        public const string Reschedule = "APPOINTMENT_RESCHEDULE";
        public const string CheckIn = "APPOINTMENT_CHECKIN";
        public const string Complete = "APPOINTMENT_COMPLETE";
        public const string ManageSlots = "APPOINTMENT_MANAGE_SLOTS";
        public const string ManageWaitingList = "APPOINTMENT_MANAGE_WAITING_LIST";
        public const string ViewAudit = "APPOINTMENT_AUDIT_VIEW";
    }

    public static class Appointments
    {
        public const string Read = "APPOINTMENT_READ";
        public const string Create = "APPOINTMENT_CREATE";
        public const string Update = "APPOINTMENT_UPDATE";
        public const string Cancel = "APPOINTMENT_CANCEL";
        public const string Reschedule = "APPOINTMENT_RESCHEDULE";
        public const string CheckIn = "APPOINTMENT_CHECKIN";
        public const string Complete = "APPOINTMENT_COMPLETE";
    }

    public static class EMR
    {
        public const string Read = "EMR_READ";
        public const string Create = "EMR_CREATE";
        public const string Update = "EMR_UPDATE";
        public const string Finalize = "EMR_FINALIZE";
        public const string Sign = "EMR_SIGN";
        public const string Amend = "EMR_AMEND";
        public const string ViewHistorical = "EMR_VIEW_HISTORICAL";
    }

    public static class Laboratory
    {
        public const string Read = "LAB_READ";
        public const string CollectSpecimen = "LAB_COLLECT_SPECIMEN";
        public const string EnterResults = "LAB_ENTER_RESULTS";
        public const string VerifyResults = "LAB_VERIFY_RESULTS";
        public const string ApproveResults = "LAB_APPROVE_RESULTS";
        public const string PrintReport = "LAB_PRINT_REPORT";
    }

    public static class Pharmacy
    {
        public const string Read = "PHARMACY_READ";
        public const string Verify = "PHARMACY_VERIFY";
        public const string Dispense = "PHARMACY_DISPENSE";
        public const string Handover = "PHARMACY_HANDOVER";
        public const string Substitute = "PHARMACY_SUBSTITUTE";
        public const string PrintLabel = "PHARMACY_PRINT_LABEL";
    }

    public static class Billing
    {
        public const string Read = "BILLING_READ";
        public const string GenerateInvoice = "BILLING_GENERATE_INVOICE";
        public const string SubmitClaim = "BILLING_SUBMIT_CLAIM";
        public const string RecordPayment = "BILLING_RECORD_PAYMENT";
        public const string PrintReceipt = "BILLING_PRINT_RECEIPT";
        public const string WaiveDiscount = "BILLING_WAIVE_DISCOUNT";
    }

    public static class Inventory
    {
        public const string Read = "INVENTORY_READ";
        public const string ManageItems = "INVENTORY_MANAGE_ITEMS";
        public const string CreatePO = "INVENTORY_CREATE_PO";
        public const string ApprovePO = "INVENTORY_APPROVE_PO";
        public const string ReceiveGoods = "INVENTORY_RECEIVE_GOODS";
        public const string TransferStock = "INVENTORY_TRANSFER_STOCK";
        public const string AdjustStock = "INVENTORY_ADJUST_STOCK";
    }

    public static class Reporting
    {
        public const string Read = "REPORTING_READ";
        public const string ClinicalKpis = "REPORTING_CLINICAL_KPIS";
        public const string OperationalKpis = "REPORTING_OPERATIONAL_KPIS";
        public const string FinancialKpis = "REPORTING_FINANCIAL_KPIS";
        public const string SupplyChainKpis = "REPORTING_SUPPLY_CHAIN_KPIS";
        public const string ExportData = "REPORTING_EXPORT_DATA";
    }

    public static class Notification
    {
        public const string Read = "NOTIFICATION_READ";
        public const string Send = "NOTIFICATION_SEND";
        public const string ManageTemplates = "NOTIFICATION_MANAGE_TEMPLATES";
        public const string RetryDlq = "NOTIFICATION_RETRY_DLQ";
        public const string ReadIntegrations = "INTEGRATION_READ";
        public const string ManageAdapters = "INTEGRATION_MANAGE_ADAPTERS";
    }
}
