using Hospital.Domain.Appointment;
using Hospital.Domain.Authentication;
using Hospital.Domain.Authorization;
using Hospital.Domain.Billing;
using Hospital.Domain.Doctor;
using Hospital.Domain.EMR;
using Hospital.Domain.Inventory;
using Hospital.Domain.Laboratory;
using Hospital.Domain.MasterData.Common;
using Hospital.Domain.MasterData.Financial;
using Hospital.Domain.MasterData.Geographic;
using Hospital.Domain.MasterData.HumanResources;
using Hospital.Domain.MasterData.Inventory;
using Hospital.Domain.MasterData.Laboratory;
using Hospital.Domain.MasterData.Medical;
using Hospital.Domain.MasterData.Organization;
using Hospital.Domain.MasterData.Pharmacy;
using Hospital.Domain.Notification;
using Hospital.Domain.Patient;
using Hospital.Domain.Pharmacy;
using Hospital.Domain.Reporting;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Persistence;

public sealed class HospitalDbContext(DbContextOptions<HospitalDbContext> options) : DbContext(options)
{
    // Authentication DbSets (Phase 03 - auth schema)
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    public DbSet<UserCredential> UserCredentials => Set<UserCredential>();

    public DbSet<AuthenticationSession> AuthenticationSessions => Set<AuthenticationSession>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();

    public DbSet<LoginHistory> LoginHistory => Set<LoginHistory>();

    // Authorization DbSets (Phase 04 - auth schema)
    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<PermissionCategory> PermissionCategories => Set<PermissionCategory>();

    public DbSet<PermissionGroup> PermissionGroups => Set<PermissionGroup>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<RoleHierarchy> RoleHierarchies => Set<RoleHierarchy>();

    public DbSet<AuditPermissionChange> AuditPermissionChanges => Set<AuditPermissionChange>();

    // Master Data DbSets (Phase 05 - master schema)
    public DbSet<HospitalProfile> HospitalProfiles => Set<HospitalProfile>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Building> Buildings => Set<Building>();

    public DbSet<Floor> Floors => Set<Floor>();

    public DbSet<Ward> Wards => Set<Ward>();

    public DbSet<Room> Rooms => Set<Room>();

    public DbSet<Bed> Beds => Set<Bed>();

    public DbSet<Country> Countries => Set<Country>();

    public DbSet<StateMaster> States => Set<StateMaster>();

    public DbSet<CityMaster> Cities => Set<CityMaster>();

    public DbSet<MedicalSpecialty> MedicalSpecialties => Set<MedicalSpecialty>();

    public DbSet<JobTitle> JobTitles => Set<JobTitle>();

    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();

    public DbSet<ItemCategory> ItemCategories => Set<ItemCategory>();

    public DbSet<LabTestCategory> LabTestCategories => Set<LabTestCategory>();

    public DbSet<DrugCategory> DrugCategories => Set<DrugCategory>();

    public DbSet<AuditMasterDataChange> AuditMasterDataChanges => Set<AuditMasterDataChange>();

    public DbSet<MasterDataOutboxMessage> MasterDataOutboxMessages => Set<MasterDataOutboxMessage>();

    // Employee DbSets (Phase 06 - employee schema)
    public DbSet<Domain.Employee.Employee> Employees => Set<Domain.Employee.Employee>();

    public DbSet<Domain.Employee.EmployeeAssignment> EmployeeAssignments => Set<Domain.Employee.EmployeeAssignment>();

    public DbSet<Domain.Employee.EmployeeLicense> EmployeeLicenses => Set<Domain.Employee.EmployeeLicense>();

    public DbSet<Domain.Employee.EmployeeDocument> EmployeeDocuments => Set<Domain.Employee.EmployeeDocument>();

    public DbSet<Domain.Employee.EmployeeTimelineEvent> EmployeeTimelineEvents => Set<Domain.Employee.EmployeeTimelineEvent>();

    public DbSet<Domain.Employee.AuditEmployeeChange> AuditEmployeeChanges => Set<Domain.Employee.AuditEmployeeChange>();

    public DbSet<Domain.Employee.EmployeeOutboxMessage> EmployeeOutboxMessages => Set<Domain.Employee.EmployeeOutboxMessage>();

    // Patient DbSets (Phase 07 - patient schema)
    public DbSet<Domain.Patient.Patient> Patients => Set<Domain.Patient.Patient>();

    public DbSet<PatientIdentifier> PatientIdentifiers => Set<PatientIdentifier>();

    public DbSet<EmergencyContact> EmergencyContacts => Set<EmergencyContact>();

    public DbSet<PatientInsurance> PatientInsurances => Set<PatientInsurance>();

    public DbSet<PatientClinicalProfile> PatientClinicalProfiles => Set<PatientClinicalProfile>();

    public DbSet<PatientRegistrationHistory> PatientRegistrationHistories => Set<PatientRegistrationHistory>();

    public DbSet<PatientRelationship> PatientRelationships => Set<PatientRelationship>();

    public DbSet<PatientConsent> PatientConsents => Set<PatientConsent>();

    public DbSet<PatientConsentVersion> PatientConsentVersions => Set<PatientConsentVersion>();

    public DbSet<PatientMergeLog> PatientMergeLogs => Set<PatientMergeLog>();

    public DbSet<PatientTimelineEvent> PatientTimelineEvents => Set<PatientTimelineEvent>();

    public DbSet<AuditPatientChange> AuditPatientChanges => Set<AuditPatientChange>();

    public DbSet<PatientOutboxMessage> PatientOutboxMessages => Set<PatientOutboxMessage>();

    // Doctor DbSets (Phase 08 - doctor schema)
    public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();

    public DbSet<DoctorSpecialty> DoctorSpecialties => Set<DoctorSpecialty>();

    public DbSet<DoctorPrivilege> DoctorPrivileges => Set<DoctorPrivilege>();

    public DbSet<DoctorPrivilegeVersion> DoctorPrivilegeVersions => Set<DoctorPrivilegeVersion>();

    public DbSet<DoctorCertification> DoctorCertifications => Set<DoctorCertification>();

    public DbSet<DoctorFacilityAssignment> DoctorFacilityAssignments => Set<DoctorFacilityAssignment>();

    public DbSet<DoctorTimelineEvent> DoctorTimelineEvents => Set<DoctorTimelineEvent>();

    public DbSet<AuditDoctorChange> AuditDoctorChanges => Set<AuditDoctorChange>();

    public DbSet<DoctorOutboxMessage> DoctorOutboxMessages => Set<DoctorOutboxMessage>();

    // Appointment DbSets (Phase 09 - appointment schema)
    public DbSet<Domain.Appointment.Appointment> Appointments => Set<Domain.Appointment.Appointment>();

    public DbSet<AppointmentSlot> AppointmentSlots => Set<AppointmentSlot>();

    public DbSet<AppointmentWaitingList> AppointmentWaitingLists => Set<AppointmentWaitingList>();

    public DbSet<RecurringAppointmentSeries> RecurringAppointmentSeries => Set<RecurringAppointmentSeries>();

    public DbSet<RecurringSeriesException> RecurringSeriesExceptions => Set<RecurringSeriesException>();

    public DbSet<AppointmentResourceAssignment> AppointmentResourceAssignments => Set<AppointmentResourceAssignment>();

    public DbSet<AppointmentTimelineEvent> AppointmentTimelineEvents => Set<AppointmentTimelineEvent>();

    public DbSet<AuditAppointmentChange> AuditAppointmentChanges => Set<AuditAppointmentChange>();

    public DbSet<AppointmentOutboxMessage> AppointmentOutboxMessages => Set<AppointmentOutboxMessage>();

    // EMR DbSets (Phase 10 - emr schema)
    public DbSet<ClinicalEncounter> ClinicalEncounters => Set<ClinicalEncounter>();

    public DbSet<VitalSign> VitalSigns => Set<VitalSign>();

    public DbSet<EncounterDiagnosis> EncounterDiagnoses => Set<EncounterDiagnosis>();

    public DbSet<Prescription> Prescriptions => Set<Prescription>();

    public DbSet<MedicalOrder> MedicalOrders => Set<MedicalOrder>();

    public DbSet<EncounterAmendment> EncounterAmendments => Set<EncounterAmendment>();

    public DbSet<EncounterTimelineEvent> EncounterTimelineEvents => Set<EncounterTimelineEvent>();

    public DbSet<AuditEncounterChange> AuditEncounterChanges => Set<AuditEncounterChange>();

    public DbSet<EMROutboxMessage> EMROutboxMessages => Set<EMROutboxMessage>();

    // Laboratory DbSets (Phase 11 - laboratory schema)
    public DbSet<LabOrder> LabOrders => Set<LabOrder>();

    public DbSet<LabSpecimen> LabSpecimens => Set<LabSpecimen>();

    public DbSet<LabResult> LabResults => Set<LabResult>();

    public DbSet<LabTestParameterResult> LabTestParameterResults => Set<LabTestParameterResult>();

    public DbSet<CriticalLabAlert> CriticalLabAlerts => Set<CriticalLabAlert>();

    public DbSet<LabTimelineEvent> LabTimelineEvents => Set<LabTimelineEvent>();

    public DbSet<AuditLabChange> AuditLabChanges => Set<AuditLabChange>();

    public DbSet<LabOutboxMessage> LabOutboxMessages => Set<LabOutboxMessage>();

    // Pharmacy DbSets (Phase 12 - pharmacy schema)
    public DbSet<PharmacyOrder> PharmacyOrders => Set<PharmacyOrder>();

    public DbSet<PharmacistVerification> PharmacistVerifications => Set<PharmacistVerification>();

    public DbSet<DispensingRecord> DispensingRecords => Set<DispensingRecord>();

    public DbSet<PatientHandoverRecord> PatientHandoverRecords => Set<PatientHandoverRecord>();

    public DbSet<PharmacyTimelineEvent> PharmacyTimelineEvents => Set<PharmacyTimelineEvent>();

    public DbSet<AuditPharmacyChange> AuditPharmacyChanges => Set<AuditPharmacyChange>();

    public DbSet<PharmacyOutboxMessage> PharmacyOutboxMessages => Set<PharmacyOutboxMessage>();

    // Billing DbSets (Phase 13 - billing schema)
    public DbSet<BillingInvoice> BillingInvoices => Set<BillingInvoice>();

    public DbSet<InvoiceLineItem> InvoiceLineItems => Set<InvoiceLineItem>();

    public DbSet<InsuranceClaim> InsuranceClaims => Set<InsuranceClaim>();

    public DbSet<PaymentReceipt> PaymentReceipts => Set<PaymentReceipt>();

    public DbSet<BillingTimelineEvent> BillingTimelineEvents => Set<BillingTimelineEvent>();

    public DbSet<AuditBillingChange> AuditBillingChanges => Set<AuditBillingChange>();

    public DbSet<BillingOutboxMessage> BillingOutboxMessages => Set<BillingOutboxMessage>();

    // Inventory DbSets (Phase 14 - inventory schema)
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

    public DbSet<StockBatch> StockBatches => Set<StockBatch>();

    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();

    public DbSet<PurchaseOrderLineItem> PurchaseOrderLineItems => Set<PurchaseOrderLineItem>();

    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();

    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    public DbSet<InventoryTimelineEvent> InventoryTimelineEvents => Set<InventoryTimelineEvent>();

    public DbSet<AuditInventoryChange> AuditInventoryChanges => Set<AuditInventoryChange>();

    public DbSet<InventoryOutboxMessage> InventoryOutboxMessages => Set<InventoryOutboxMessage>();

    // Reporting DbSets (Phase 15 - reporting schema)
    public DbSet<ClinicalKpiSummary> ClinicalKpiSummaries => Set<ClinicalKpiSummary>();

    public DbSet<OperationalKpiSummary> OperationalKpiSummaries => Set<OperationalKpiSummary>();

    public DbSet<FinancialKpiSummary> FinancialKpiSummaries => Set<FinancialKpiSummary>();

    public DbSet<SupplyChainKpiSummary> SupplyChainKpiSummaries => Set<SupplyChainKpiSummary>();

    public DbSet<ReportingTimelineEvent> ReportingTimelineEvents => Set<ReportingTimelineEvent>();

    public DbSet<AuditReportingChange> AuditReportingChanges => Set<AuditReportingChange>();

    public DbSet<ReportingOutboxMessage> ReportingOutboxMessages => Set<ReportingOutboxMessage>();

    // Notification DbSets (Phase 16 - notification schema)
    public DbSet<NotificationMessage> NotificationMessages => Set<NotificationMessage>();

    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();

    public DbSet<ExternalIntegrationMessage> ExternalIntegrationMessages => Set<ExternalIntegrationMessage>();

    public DbSet<DeliveryAttempt> DeliveryAttempts => Set<DeliveryAttempt>();

    public DbSet<NotificationTimelineEvent> NotificationTimelineEvents => Set<NotificationTimelineEvent>();

    public DbSet<AuditNotificationChange> AuditNotificationChanges => Set<AuditNotificationChange>();

    public DbSet<NotificationOutboxMessage> NotificationOutboxMessages => Set<NotificationOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.HasDefaultSchema("auth");

        // --- Authentication Mappings (Phase 03) ---
        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Username).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.Username).IsUnique();
            entity.HasOne(x => x.Credential).WithOne(x => x.UserAccount).HasForeignKey<UserCredential>(x => x.UserAccountId);
            entity.HasMany(x => x.Sessions).WithOne(x => x.UserAccount).HasForeignKey(x => x.UserAccountId);
            entity.HasMany(x => x.RefreshTokens).WithOne(x => x.UserAccount).HasForeignKey(x => x.UserAccountId);
            entity.HasMany(x => x.PasswordResetTokens).WithOne(x => x.UserAccount).HasForeignKey(x => x.UserAccountId);
            entity.HasMany(x => x.LoginHistory).WithOne(x => x.UserAccount).HasForeignKey(x => x.UserAccountId);
        });

        modelBuilder.Entity<UserCredential>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
        });

        modelBuilder.Entity<AuthenticationSession>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DeviceName).HasMaxLength(128).IsRequired();
            entity.Property(x => x.IpAddress).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.UserAccountId, x.RevokedAt, x.ExpiresAt });
            entity.HasMany(x => x.RefreshTokens).WithOne(x => x.AuthenticationSession).HasForeignKey(x => x.AuthenticationSessionId);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
            entity.Property(x => x.RevocationReason).HasMaxLength(256);
            entity.HasIndex(x => x.TokenHash).IsUnique();
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.TokenHash).IsUnique();
        });

        modelBuilder.Entity<LoginHistory>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Identifier).HasMaxLength(256).IsRequired();
            entity.Property(x => x.IpAddress).HasMaxLength(64).IsRequired();
            entity.Property(x => x.DeviceName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.UserAccountId, x.OccurredAt });
        });

        // --- Authorization Mappings (Phase 04) ---
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(512);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<PermissionCategory>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasMany(x => x.Groups).WithOne(x => x.Category).HasForeignKey(x => x.CategoryId);
        });

        modelBuilder.Entity<PermissionGroup>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Action).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId);
            entity.HasOne(x => x.Group).WithMany().HasForeignKey(x => x.GroupId);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.RoleId, x.PermissionId }).IsUnique();
            entity.HasOne(x => x.Role).WithMany(x => x.RolePermissions).HasForeignKey(x => x.RoleId);
            entity.HasOne(x => x.Permission).WithMany().HasForeignKey(x => x.PermissionId);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserAccountId, x.RoleId }).IsUnique();
            entity.HasOne(x => x.UserAccount).WithMany().HasForeignKey(x => x.UserAccountId);
            entity.HasOne(x => x.Role).WithMany(x => x.UserRoles).HasForeignKey(x => x.RoleId);
        });

        modelBuilder.Entity<RoleHierarchy>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ParentRoleId, x.ChildRoleId }).IsUnique();
            entity.HasOne(x => x.ParentRole).WithMany(x => x.ParentHierarchies).HasForeignKey(x => x.ParentRoleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ChildRole).WithMany(x => x.ChildHierarchies).HasForeignKey(x => x.ChildRoleId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditPermissionChange>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(64).IsRequired();
            entity.Property(x => x.PermissionCode).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Action).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        // --- Master Data Mappings (Phase 05 - master schema) ---
        ConfigureMasterEntity<HospitalProfile>(modelBuilder, "hospital_profiles");
        ConfigureMasterEntity<Department>(modelBuilder, "departments");
        ConfigureMasterEntity<Building>(modelBuilder, "buildings");
        ConfigureMasterEntity<Floor>(modelBuilder, "floors");
        ConfigureMasterEntity<Ward>(modelBuilder, "wards");
        ConfigureMasterEntity<Room>(modelBuilder, "rooms");
        ConfigureMasterEntity<Bed>(modelBuilder, "beds");
        ConfigureMasterEntity<Country>(modelBuilder, "countries");
        ConfigureMasterEntity<StateMaster>(modelBuilder, "states");
        ConfigureMasterEntity<CityMaster>(modelBuilder, "cities");
        ConfigureMasterEntity<MedicalSpecialty>(modelBuilder, "specialties");
        ConfigureMasterEntity<JobTitle>(modelBuilder, "job_titles");
        ConfigureMasterEntity<PaymentMethod>(modelBuilder, "payment_methods");
        ConfigureMasterEntity<ItemCategory>(modelBuilder, "item_categories");
        ConfigureMasterEntity<LabTestCategory>(modelBuilder, "lab_test_categories");
        ConfigureMasterEntity<DrugCategory>(modelBuilder, "drug_categories");

        modelBuilder.Entity<AuditMasterDataChange>(entity =>
        {
            entity.ToTable("audit_master_data_changes", "master");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.Property(x => x.ChangedBy).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<MasterDataOutboxMessage>(entity =>
        {
            entity.ToTable("master_data_outbox_messages", "master");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Employee Mappings (Phase 06 - employee schema) ---
        modelBuilder.Entity<Domain.Employee.Employee>(entity =>
        {
            entity.ToTable("employees", "employee");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EmployeeNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.FirstName).HasMaxLength(64).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(64).IsRequired();
            entity.Property(x => x.MiddleName).HasMaxLength(64);
            entity.Property(x => x.OfficialEmail).HasMaxLength(256);
            entity.Property(x => x.OfficialPhone).HasMaxLength(64);

            entity.HasIndex(x => new { x.TenantId, x.EmployeeNumber }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.Status });
            entity.HasIndex(x => new { x.TenantId, x.PrimaryDepartmentId });
            entity.HasIndex(x => x.UserAccountId);
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.Assignments).WithOne().HasForeignKey(x => x.EmployeeId);
            entity.HasMany(x => x.Licenses).WithOne().HasForeignKey(x => x.EmployeeId);
            entity.HasMany(x => x.Documents).WithOne().HasForeignKey(x => x.EmployeeId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.EmployeeId);
        });

        modelBuilder.Entity<Domain.Employee.EmployeeAssignment>(entity =>
        {
            entity.ToTable("employee_assignments", "employee");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.EmployeeId, x.EffectiveFrom });
        });

        modelBuilder.Entity<Domain.Employee.EmployeeLicense>(entity =>
        {
            entity.ToTable("employee_licenses", "employee");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.LicenseType).HasMaxLength(64).IsRequired();
            entity.Property(x => x.LicenseNumber).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EmployeeId, x.ExpiryDate });
        });

        modelBuilder.Entity<Domain.Employee.EmployeeDocument>(entity =>
        {
            entity.ToTable("employee_documents", "employee");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DocumentType).HasMaxLength(64).IsRequired();
            entity.Property(x => x.FileName).HasMaxLength(256).IsRequired();
            entity.Property(x => x.FileStorageKey).HasMaxLength(512).IsRequired();
            entity.HasIndex(x => x.EmployeeId);
        });

        modelBuilder.Entity<Domain.Employee.EmployeeTimelineEvent>(entity =>
        {
            entity.ToTable("employee_timeline_events", "employee");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.EmployeeId, x.OccurredAt });
        });

        modelBuilder.Entity<Domain.Employee.AuditEmployeeChange>(entity =>
        {
            entity.ToTable("audit_employee_changes", "employee");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<Domain.Employee.EmployeeOutboxMessage>(entity =>
        {
            entity.ToTable("employee_outbox_messages", "employee");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Patient Mappings (Phase 07 - patient schema) ---
        modelBuilder.Entity<Domain.Patient.Patient>(entity =>
        {
            entity.ToTable("patients", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Mrn).HasMaxLength(64).IsRequired();
            entity.Property(x => x.FirstName).HasMaxLength(64).IsRequired();
            entity.Property(x => x.LastName).HasMaxLength(64).IsRequired();
            entity.Property(x => x.MiddleName).HasMaxLength(64);
            entity.Property(x => x.Gender).HasMaxLength(32).IsRequired();
            entity.Property(x => x.NationalId).HasMaxLength(64);
            entity.Property(x => x.Phone).HasMaxLength(64);
            entity.Property(x => x.Email).HasMaxLength(256);

            entity.HasIndex(x => x.Mrn).IsUnique();
            entity.HasIndex(x => x.NationalId);
            entity.HasIndex(x => x.Phone);
            entity.HasIndex(x => x.DateOfBirth);
            entity.HasIndex(x => x.LastName);
            entity.HasIndex(x => x.Status);
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.Identifiers).WithOne().HasForeignKey(x => x.PatientId);
            entity.HasMany(x => x.EmergencyContacts).WithOne().HasForeignKey(x => x.PatientId);
            entity.HasMany(x => x.InsurancePolicies).WithOne().HasForeignKey(x => x.PatientId);
            entity.HasOne(x => x.ClinicalProfile).WithOne().HasForeignKey<PatientClinicalProfile>(x => x.PatientId);
            entity.HasMany(x => x.RegistrationHistories).WithOne().HasForeignKey(x => x.PatientId);
            entity.HasMany(x => x.Consents).WithOne().HasForeignKey(x => x.PatientId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.PatientId);
        });

        modelBuilder.Entity<EmergencyContact>(entity =>
        {
            entity.ToTable("emergency_contacts", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Relationship).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.PatientId, x.Priority });
        });

        modelBuilder.Entity<PatientInsurance>(entity =>
        {
            entity.ToTable("patient_insurances", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProviderName).HasMaxLength(128).IsRequired();
            entity.Property(x => x.PolicyNumber).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.PolicyNumber);
            entity.HasIndex(x => new { x.PatientId, x.IsPrimary });
        });

        modelBuilder.Entity<PatientClinicalProfile>(entity =>
        {
            entity.ToTable("patient_clinical_profiles", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BloodGroup).HasMaxLength(16).IsRequired();
            entity.HasIndex(x => x.PatientId).IsUnique();
        });

        modelBuilder.Entity<PatientIdentifier>(entity =>
        {
            entity.ToTable("patient_identifiers", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.IdentifierType).HasMaxLength(64).IsRequired();
            entity.Property(x => x.IdentifierValue).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.PatientId, x.IdentifierType, x.IdentifierValue });
        });

        modelBuilder.Entity<PatientRegistrationHistory>(entity =>
        {
            entity.ToTable("patient_registration_histories", "patient");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PatientId, x.RegisteredAt });
        });

        modelBuilder.Entity<PatientRelationship>(entity =>
        {
            entity.ToTable("patient_relationships", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RelationshipType).HasMaxLength(64).IsRequired();
            entity.Property(x => x.RelatedPersonName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.PatientId);
        });

        modelBuilder.Entity<PatientConsent>(entity =>
        {
            entity.ToTable("patient_consents", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ConsentType).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.PatientId, x.ConsentType });
            entity.HasMany(x => x.Versions).WithOne().HasForeignKey(x => x.ConsentId);
        });

        modelBuilder.Entity<PatientConsentVersion>(entity =>
        {
            entity.ToTable("patient_consent_versions", "patient");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ConsentId, x.EffectiveFrom });
        });

        modelBuilder.Entity<PatientMergeLog>(entity =>
        {
            entity.ToTable("patient_merge_logs", "patient");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PrimaryPatientId, x.TargetPatientId });
        });

        modelBuilder.Entity<PatientTimelineEvent>(entity =>
        {
            entity.ToTable("patient_timeline_events", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.PatientId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditPatientChange>(entity =>
        {
            entity.ToTable("audit_patient_changes", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<PatientOutboxMessage>(entity =>
        {
            entity.ToTable("patient_outbox_messages", "patient");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Doctor Mappings (Phase 08 - doctor schema) ---
        modelBuilder.Entity<DoctorProfile>(entity =>
        {
            entity.ToTable("doctor_profiles", "doctor");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DoctorCode).HasMaxLength(64).IsRequired();
            entity.Property(x => x.MedicalCouncilRegistrationNumber).HasMaxLength(128).IsRequired();
            entity.Property(x => x.LicensingBoard).HasMaxLength(128).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.DoctorCode }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.EmployeeId }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.PrimarySpecialtyId });
            entity.HasIndex(x => new { x.TenantId, x.CredentialStatus });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.Specialties).WithOne().HasForeignKey(x => x.DoctorProfileId);
            entity.HasMany(x => x.Privileges).WithOne().HasForeignKey(x => x.DoctorProfileId);
            entity.HasMany(x => x.Certifications).WithOne().HasForeignKey(x => x.DoctorProfileId);
            entity.HasMany(x => x.FacilityAssignments).WithOne().HasForeignKey(x => x.DoctorProfileId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.DoctorProfileId);
        });

        modelBuilder.Entity<DoctorSpecialty>(entity =>
        {
            entity.ToTable("doctor_specialties", "doctor");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.DoctorProfileId, x.MedicalSpecialtyId });
        });

        modelBuilder.Entity<DoctorPrivilege>(entity =>
        {
            entity.ToTable("doctor_privileges", "doctor");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PrivilegeCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.DoctorProfileId, x.PrivilegeCode });
            entity.HasMany(x => x.Versions).WithOne().HasForeignKey(x => x.PrivilegeId);
        });

        modelBuilder.Entity<DoctorPrivilegeVersion>(entity =>
        {
            entity.ToTable("doctor_privilege_versions", "doctor");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PrivilegeId, x.EffectiveFrom });
        });

        modelBuilder.Entity<DoctorCertification>(entity =>
        {
            entity.ToTable("doctor_certifications", "doctor");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CertificationType).HasMaxLength(64).IsRequired();
            entity.Property(x => x.CertificationNumber).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.DoctorProfileId, x.ExpiryDate });
        });

        modelBuilder.Entity<DoctorFacilityAssignment>(entity =>
        {
            entity.ToTable("doctor_facility_assignments", "doctor");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.DoctorProfileId, x.ClinicId });
        });

        modelBuilder.Entity<DoctorTimelineEvent>(entity =>
        {
            entity.ToTable("doctor_timeline_events", "doctor");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.DoctorProfileId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditDoctorChange>(entity =>
        {
            entity.ToTable("audit_doctor_changes", "doctor");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<DoctorOutboxMessage>(entity =>
        {
            entity.ToTable("doctor_outbox_messages", "doctor");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Appointment Mappings (Phase 09 - appointment schema) ---
        modelBuilder.Entity<Domain.Appointment.Appointment>(entity =>
        {
            entity.ToTable("appointments", "appointment");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AppointmentNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.FacilityTimeZone).HasMaxLength(64).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.AppointmentNumber }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.DoctorProfileId, x.AppointmentDate });
            entity.HasIndex(x => new { x.TenantId, x.PatientId, x.AppointmentDate });
            entity.HasIndex(x => new { x.TenantId, x.Status });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.AppointmentId);
        });

        modelBuilder.Entity<AppointmentSlot>(entity =>
        {
            entity.ToTable("appointment_slots", "appointment");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.DoctorProfileId, x.SlotDate, x.StartUtc });
        });

        modelBuilder.Entity<AppointmentWaitingList>(entity =>
        {
            entity.ToTable("appointment_waiting_lists", "appointment");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.DoctorProfileId, x.PreferredDate, x.IsFulfilled });
        });

        modelBuilder.Entity<RecurringAppointmentSeries>(entity =>
        {
            entity.ToTable("recurring_appointment_series", "appointment");
            entity.HasKey(x => x.Id);
            entity.HasMany(x => x.Exceptions).WithOne().HasForeignKey(x => x.SeriesId);
        });

        modelBuilder.Entity<RecurringSeriesException>(entity =>
        {
            entity.ToTable("recurring_series_exceptions", "appointment");
            entity.HasKey(x => x.Id);
        });

        modelBuilder.Entity<AppointmentResourceAssignment>(entity =>
        {
            entity.ToTable("appointment_resource_assignments", "appointment");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.AppointmentId, x.ResourceType });
        });

        modelBuilder.Entity<AppointmentTimelineEvent>(entity =>
        {
            entity.ToTable("appointment_timeline_events", "appointment");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.AppointmentId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditAppointmentChange>(entity =>
        {
            entity.ToTable("audit_appointment_changes", "appointment");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<AppointmentOutboxMessage>(entity =>
        {
            entity.ToTable("appointment_outbox_messages", "appointment");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- EMR Mappings (Phase 10 - emr schema) ---
        modelBuilder.Entity<ClinicalEncounter>(entity =>
        {
            entity.ToTable("clinical_encounters", "emr");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EncounterNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ChiefComplaint).HasMaxLength(512).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.EncounterNumber }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.PatientId, x.StartedAt });
            entity.HasIndex(x => new { x.TenantId, x.DoctorProfileId, x.StartedAt });
            entity.HasIndex(x => new { x.TenantId, x.Status });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.Vitals).WithOne().HasForeignKey(x => x.EncounterId);
            entity.HasMany(x => x.Diagnoses).WithOne().HasForeignKey(x => x.EncounterId);
            entity.HasMany(x => x.Prescriptions).WithOne().HasForeignKey(x => x.EncounterId);
            entity.HasMany(x => x.MedicalOrders).WithOne().HasForeignKey(x => x.EncounterId);
            entity.HasMany(x => x.Amendments).WithOne().HasForeignKey(x => x.EncounterId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.EncounterId);
        });

        modelBuilder.Entity<VitalSign>(entity =>
        {
            entity.ToTable("vital_signs", "emr");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.EncounterId, x.RecordedAt });
        });

        modelBuilder.Entity<EncounterDiagnosis>(entity =>
        {
            entity.ToTable("encounter_diagnoses", "emr");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Icd10Code).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => new { x.EncounterId, x.Icd10Code });
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.ToTable("prescriptions", "emr");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.MedicationName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EncounterId, x.PatientId });
        });

        modelBuilder.Entity<MedicalOrder>(entity =>
        {
            entity.ToTable("medical_orders", "emr");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderType).HasMaxLength(64).IsRequired();
            entity.Property(x => x.TestOrProcedureName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EncounterId, x.OrderType, x.Status });
        });

        modelBuilder.Entity<EncounterAmendment>(entity =>
        {
            entity.ToTable("encounter_amendments", "emr");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AmendmentReason).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => new { x.EncounterId, x.AmendedAt });
        });

        modelBuilder.Entity<EncounterTimelineEvent>(entity =>
        {
            entity.ToTable("encounter_timeline_events", "emr");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.EncounterId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditEncounterChange>(entity =>
        {
            entity.ToTable("audit_encounter_changes", "emr");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<EMROutboxMessage>(entity =>
        {
            entity.ToTable("emr_outbox_messages", "emr");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Laboratory Mappings (Phase 11 - laboratory schema) ---
        modelBuilder.Entity<LabOrder>(entity =>
        {
            entity.ToTable("lab_orders", "laboratory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.LabOrderNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.TestCategoryName).HasMaxLength(128).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.LabOrderNumber }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.PatientId, x.OrderedAt });
            entity.HasIndex(x => new { x.TenantId, x.OrderingDoctorId, x.OrderedAt });
            entity.HasIndex(x => new { x.TenantId, x.Status });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.Specimens).WithOne().HasForeignKey(x => x.LabOrderId);
            entity.HasMany(x => x.Results).WithOne().HasForeignKey(x => x.LabOrderId);
            entity.HasMany(x => x.CriticalAlerts).WithOne().HasForeignKey(x => x.LabOrderId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.LabOrderId);
        });

        modelBuilder.Entity<LabSpecimen>(entity =>
        {
            entity.ToTable("lab_specimens", "laboratory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AccessionNumber).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.LabOrderId, x.AccessionNumber });
        });

        modelBuilder.Entity<LabResult>(entity =>
        {
            entity.ToTable("lab_results", "laboratory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TestName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.LabOrderId, x.Status });
            entity.HasMany(x => x.Parameters).WithOne().HasForeignKey(x => x.LabResultId);
        });

        modelBuilder.Entity<LabTestParameterResult>(entity =>
        {
            entity.ToTable("lab_test_parameter_results", "laboratory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ParameterName).HasMaxLength(128).IsRequired();
            entity.Property(x => x.UnitOfMeasurement).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => new { x.LabResultId, x.ParameterName });
        });

        modelBuilder.Entity<CriticalLabAlert>(entity =>
        {
            entity.ToTable("critical_lab_alerts", "laboratory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ParameterName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.LabOrderId, x.PatientId, x.IsAcknowledged });
        });

        modelBuilder.Entity<LabTimelineEvent>(entity =>
        {
            entity.ToTable("lab_timeline_events", "laboratory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.LabOrderId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditLabChange>(entity =>
        {
            entity.ToTable("audit_lab_changes", "laboratory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<LabOutboxMessage>(entity =>
        {
            entity.ToTable("lab_outbox_messages", "laboratory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Pharmacy Mappings (Phase 12 - pharmacy schema) ---
        modelBuilder.Entity<PharmacyOrder>(entity =>
        {
            entity.ToTable("pharmacy_orders", "pharmacy");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PharmacyOrderNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.MedicationName).HasMaxLength(128).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.PharmacyOrderNumber }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.PatientId, x.OrderedAt });
            entity.HasIndex(x => new { x.TenantId, x.DoctorProfileId, x.OrderedAt });
            entity.HasIndex(x => new { x.TenantId, x.Status });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasOne(x => x.Verification).WithOne().HasForeignKey<PharmacistVerification>(x => x.PharmacyOrderId);
            entity.HasOne(x => x.Handover).WithOne().HasForeignKey<PatientHandoverRecord>(x => x.PharmacyOrderId);
            entity.HasMany(x => x.DispensingRecords).WithOne().HasForeignKey(x => x.PharmacyOrderId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.PharmacyOrderId);
        });

        modelBuilder.Entity<PharmacistVerification>(entity =>
        {
            entity.ToTable("pharmacist_verifications", "pharmacy");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PharmacyOrderId, x.Status });
        });

        modelBuilder.Entity<DispensingRecord>(entity =>
        {
            entity.ToTable("dispensing_records", "pharmacy");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BatchNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.LotNumber).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.PharmacyOrderId, x.BatchNumber });
        });

        modelBuilder.Entity<PatientHandoverRecord>(entity =>
        {
            entity.ToTable("patient_handover_records", "pharmacy");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RecipientName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.PharmacyOrderId, x.HandedOverAt });
        });

        modelBuilder.Entity<PharmacyTimelineEvent>(entity =>
        {
            entity.ToTable("pharmacy_timeline_events", "pharmacy");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.PharmacyOrderId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditPharmacyChange>(entity =>
        {
            entity.ToTable("audit_pharmacy_changes", "pharmacy");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<PharmacyOutboxMessage>(entity =>
        {
            entity.ToTable("pharmacy_outbox_messages", "pharmacy");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Billing Mappings (Phase 13 - billing schema) ---
        modelBuilder.Entity<BillingInvoice>(entity =>
        {
            entity.ToTable("billing_invoices", "billing");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.InvoiceNumber).HasMaxLength(64).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.InvoiceNumber }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.PatientId, x.InvoiceDate });
            entity.HasIndex(x => new { x.TenantId, x.DoctorProfileId, x.InvoiceDate });
            entity.HasIndex(x => new { x.TenantId, x.Status });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.LineItems).WithOne().HasForeignKey(x => x.BillingInvoiceId);
            entity.HasMany(x => x.Claims).WithOne().HasForeignKey(x => x.BillingInvoiceId);
            entity.HasMany(x => x.Receipts).WithOne().HasForeignKey(x => x.BillingInvoiceId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.BillingInvoiceId);
        });

        modelBuilder.Entity<InvoiceLineItem>(entity =>
        {
            entity.ToTable("invoice_line_items", "billing");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ItemCode).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ItemDescription).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => new { x.BillingInvoiceId, x.Category });
        });

        modelBuilder.Entity<InsuranceClaim>(entity =>
        {
            entity.ToTable("insurance_claims", "billing");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ClaimNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.InsuranceProviderName).HasMaxLength(128).IsRequired();
            entity.Property(x => x.PolicyNumber).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.BillingInvoiceId, x.ClaimNumber });
        });

        modelBuilder.Entity<PaymentReceipt>(entity =>
        {
            entity.ToTable("payment_receipts", "billing");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ReceiptNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.PaymentMethodName).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.BillingInvoiceId, x.ReceiptNumber });
        });

        modelBuilder.Entity<BillingTimelineEvent>(entity =>
        {
            entity.ToTable("billing_timeline_events", "billing");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.BillingInvoiceId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditBillingChange>(entity =>
        {
            entity.ToTable("audit_billing_changes", "billing");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<BillingOutboxMessage>(entity =>
        {
            entity.ToTable("billing_outbox_messages", "billing");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Inventory Mappings (Phase 14 - inventory schema) ---
        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.ToTable("inventory_items", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ItemCode).HasMaxLength(64).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.ItemCode }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.WarehouseId, x.ItemCategoryId });
            entity.HasIndex(x => new { x.TenantId, x.Status });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.Batches).WithOne().HasForeignKey(x => x.InventoryItemId);
            entity.HasMany(x => x.Movements).WithOne().HasForeignKey(x => x.InventoryItemId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.InventoryItemId);
        });

        modelBuilder.Entity<StockBatch>(entity =>
        {
            entity.ToTable("stock_batches", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BatchNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.LotNumber).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.InventoryItemId, x.BatchNumber });
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.ToTable("purchase_orders", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PurchaseOrderNumber).HasMaxLength(64).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.PurchaseOrderNumber }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.SupplierId, x.OrderDate });
            entity.HasIndex(x => new { x.TenantId, x.WarehouseId, x.OrderDate });
            entity.HasIndex(x => new { x.TenantId, x.Status });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.LineItems).WithOne().HasForeignKey(x => x.PurchaseOrderId);
            entity.HasMany(x => x.GoodsReceipts).WithOne().HasForeignKey(x => x.PurchaseOrderId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.PurchaseOrderId);
        });

        modelBuilder.Entity<PurchaseOrderLineItem>(entity =>
        {
            entity.ToTable("purchase_order_line_items", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ItemCode).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ItemName).HasMaxLength(256).IsRequired();
            entity.HasIndex(x => new { x.PurchaseOrderId, x.ItemCode });
        });

        modelBuilder.Entity<GoodsReceipt>(entity =>
        {
            entity.ToTable("goods_receipts", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ReceiptNumber).HasMaxLength(64).IsRequired();
            entity.Property(x => x.DeliveryNoteNumber).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.PurchaseOrderId, x.ReceiptNumber });
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.ToTable("stock_movements", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ReferenceNumber).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.InventoryItemId, x.OccurredAt });
        });

        modelBuilder.Entity<InventoryTimelineEvent>(entity =>
        {
            entity.ToTable("inventory_timeline_events", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.InventoryItemId, x.OccurredAt });
            entity.HasIndex(x => new { x.PurchaseOrderId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditInventoryChange>(entity =>
        {
            entity.ToTable("audit_inventory_changes", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<InventoryOutboxMessage>(entity =>
        {
            entity.ToTable("inventory_outbox_messages", "inventory");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Reporting Mappings (Phase 15 - reporting schema) ---
        modelBuilder.Entity<ClinicalKpiSummary>(entity =>
        {
            entity.ToTable("clinical_kpi_summaries", "reporting");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PeriodName).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.PeriodStart, x.PeriodEnd });
        });

        modelBuilder.Entity<OperationalKpiSummary>(entity =>
        {
            entity.ToTable("operational_kpi_summaries", "reporting");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PeriodName).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.PeriodStart, x.PeriodEnd });
        });

        modelBuilder.Entity<FinancialKpiSummary>(entity =>
        {
            entity.ToTable("financial_kpi_summaries", "reporting");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PeriodName).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.PeriodStart, x.PeriodEnd });
        });

        modelBuilder.Entity<SupplyChainKpiSummary>(entity =>
        {
            entity.ToTable("supply_chain_kpi_summaries", "reporting");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PeriodName).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.PeriodStart, x.PeriodEnd });
        });

        modelBuilder.Entity<ReportingTimelineEvent>(entity =>
        {
            entity.ToTable("reporting_timeline_events", "reporting");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.AggregateId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditReportingChange>(entity =>
        {
            entity.ToTable("audit_reporting_changes", "reporting");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<ReportingOutboxMessage>(entity =>
        {
            entity.ToTable("reporting_outbox_messages", "reporting");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });

        // --- Notification Mappings (Phase 16 - notification schema) ---
        modelBuilder.Entity<NotificationMessage>(entity =>
        {
            entity.ToTable("notification_messages", "notification");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RecipientContact).HasMaxLength(256).IsRequired();
            entity.Property(x => x.TemplateCode).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Subject).HasMaxLength(256).IsRequired();

            entity.HasIndex(x => new { x.TenantId, x.RecipientContact, x.Status });
            entity.HasIndex(x => new { x.TenantId, x.Status, x.NextRetryAt });
            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasMany(x => x.Attempts).WithOne().HasForeignKey(x => x.NotificationMessageId);
            entity.HasMany(x => x.TimelineEvents).WithOne().HasForeignKey(x => x.AggregateId);
        });

        modelBuilder.Entity<NotificationTemplate>(entity =>
        {
            entity.ToTable("notification_templates", "notification");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Locale).HasMaxLength(16).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.Code, x.Locale }).IsUnique();
        });

        modelBuilder.Entity<ExternalIntegrationMessage>(entity =>
        {
            entity.ToTable("external_integration_messages", "notification");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.MessageType).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.TenantId, x.Protocol, x.IsProcessed });
        });

        modelBuilder.Entity<DeliveryAttempt>(entity =>
        {
            entity.ToTable("delivery_attempts", "notification");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.StatusCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.NotificationMessageId, x.AttemptNumber });
        });

        modelBuilder.Entity<NotificationTimelineEvent>(entity =>
        {
            entity.ToTable("notification_timeline_events", "notification");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventCode).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => new { x.AggregateId, x.OccurredAt });
        });

        modelBuilder.Entity<AuditNotificationChange>(entity =>
        {
            entity.ToTable("audit_notification_changes", "notification");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
            entity.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.EntityId, x.ChangedAt });
        });

        modelBuilder.Entity<NotificationOutboxMessage>(entity =>
        {
            entity.ToTable("notification_outbox_messages", "notification");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EventType).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OccurredAt, x.ProcessedAt });
        });
    }

    private static void ConfigureMasterEntity<T>(ModelBuilder modelBuilder, string tableName)
        where T : MasterEntity
    {
        modelBuilder.Entity<T>(entity =>
        {
            entity.ToTable(tableName, "master");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(512);
            entity.Property(x => x.ExternalCode).HasMaxLength(64);
            entity.Property(x => x.LegacyCode).HasMaxLength(64);
            entity.Property(x => x.IntegrationCode).HasMaxLength(64);

            entity.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
            entity.HasIndex(x => new { x.TenantId, x.IsActive });
            entity.HasQueryFilter(x => !x.IsDeleted);
        });
    }
}
