using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Abstractions;
using Hospital.Application.Patient.Models;
using Hospital.Domain.Patient;
using Hospital.Domain.Patient.Common;
using Hospital.SharedKernel.Errors;
using Hospital.SharedKernel.Results;

namespace Hospital.Application.Patient.Services;

public sealed class PatientCoreService : IPatientCoreService
{
    private readonly IPatientRepository patientRepository;
    private readonly IMrnGenerator mrnGenerator;

    public PatientCoreService(IPatientRepository patientRepository, IMrnGenerator mrnGenerator)
    {
        this.patientRepository = patientRepository;
        this.mrnGenerator = mrnGenerator;
    }

    public async Task<Result<PagedResult<PatientDto>>> SearchPatientsAsync(
        string? searchTerm,
        string? genderFilter,
        string? statusFilter,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        PagedResult<PatientDto> paged = await patientRepository.SearchAsync(searchTerm, genderFilter, statusFilter, pageNumber, pageSize, cancellationToken);
        return Result<PagedResult<PatientDto>>.Success(paged);
    }

    public async Task<Result<PagedResult<PatientDto>>> SearchPatientsAsync(MasterDataQueryRequest query, CancellationToken cancellationToken = default)
    {
        return await SearchPatientsAsync(query.SearchTerm, genderFilter: null, statusFilter: null, query.PageNumber, query.PageSize, cancellationToken);
    }

    public async Task<Result<PatientDetailDto>> GetPatientByIdAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        Domain.Patient.Patient? patient = await patientRepository.GetByIdAsync(patientId, cancellationToken);
        if (patient == null)
        {
            return Result<PatientDetailDto>.Failure(Error.NotFound("Patient.NotFound", $"Patient record with ID '{patientId}' was not found."));
        }

        var emergencyContacts = patient.EmergencyContacts
            .Select(c => new EmergencyContactDto(c.Id, c.Name, c.Relationship, c.Phone, c.Address, c.Priority, c.IsNextOfKin))
            .ToList();

        var insurancePolicies = patient.InsurancePolicies
            .Select(i => new PatientInsuranceDto(i.Id, i.ProviderName, i.PolicyNumber, i.GroupNumber, i.CoveragePercentage, i.StartDate, i.EndDate, i.IsPrimary, i.Status))
            .ToList();

        var consents = patient.Consents
            .Select(c => new PatientConsentDto(
                c.Id,
                c.ConsentType,
                c.IsGranted,
                c.UpdatedAt,
                c.Versions.Select(v => new PatientConsentVersionDto(v.Id, v.VersionNumber, v.IsGranted, v.UpdatedBy, v.Notes, v.EffectiveFrom, v.ExpirationDate, v.RevokedBy, v.RevokedAt)).ToList()))
            .ToList();

        var timelineEvents = patient.TimelineEvents
            .OrderByDescending(t => t.OccurredAt)
            .Select(t => new PatientTimelineEventDto(t.Id, t.Category, t.EventCode, t.Description, t.PerformedBy, t.CorrelationId, t.Workstation, t.Module, t.OccurredAt))
            .ToList();

        PatientClinicalProfileDto? clinicalProfile = patient.ClinicalProfile == null
            ? null
            : new PatientClinicalProfileDto(
                patient.ClinicalProfile.Id,
                patient.ClinicalProfile.BloodGroup,
                patient.ClinicalProfile.Allergies,
                patient.ClinicalProfile.MedicalAlerts,
                patient.ClinicalProfile.ChronicConditions,
                patient.ClinicalProfile.HighRiskFlags,
                patient.ClinicalProfile.LastUpdatedBy,
                patient.ClinicalProfile.UpdatedAt);

        var dto = new PatientDetailDto(
            patient.Id,
            patient.Mrn,
            patient.FirstName,
            patient.LastName,
            patient.FullName,
            patient.Gender,
            patient.DateOfBirth,
            patient.NationalId,
            patient.Phone,
            patient.Email,
            patient.StreetAddress,
            patient.City,
            patient.PostalCode,
            patient.PrimaryDoctorId,
            patient.OriginalFacilityId,
            patient.Status,
            patient.IsConfidential,
            clinicalProfile,
            emergencyContacts,
            insurancePolicies,
            consents,
            timelineEvents);

        return Result<PatientDetailDto>.Success(dto);
    }

    public async Task<Result<List<DuplicateMatchResult>>> CheckDuplicatesAsync(CheckDuplicateRequest request, CancellationToken cancellationToken = default)
    {
        List<DuplicateMatchResult> matches = await patientRepository.CheckDuplicatesAsync(
            request.FirstName,
            request.LastName,
            request.DateOfBirth,
            request.NationalId,
            request.Phone,
            cancellationToken);

        return Result<List<DuplicateMatchResult>>.Success(matches);
    }

    public async Task<Result<PatientDto>> RegisterPatientAsync(RegisterPatientRequest request, string? createdBy = null, CancellationToken cancellationToken = default)
    {
        string mrn = await mrnGenerator.GenerateMrnAsync(cancellationToken);
        string registrar = string.IsNullOrWhiteSpace(createdBy) ? "SYSTEM" : createdBy;

        var patient = new Domain.Patient.Patient(
            mrn,
            request.FirstName,
            request.LastName,
            request.MiddleName,
            request.Gender,
            request.DateOfBirth,
            request.NationalId,
            request.Phone,
            request.Email,
            request.StreetAddress,
            request.City,
            request.PostalCode,
            request.PrimaryDoctorId,
            request.FacilityId,
            tenantId: null,
            registeredBy: registrar);

        if (request.EmergencyContacts != null)
        {
            foreach (var c in request.EmergencyContacts)
            {
                patient.AddEmergencyContact(c.Name, c.Relationship, c.Phone, c.Address, c.Priority, c.IsNextOfKin);
            }
        }

        if (request.InsurancePolicies != null)
        {
            foreach (var i in request.InsurancePolicies)
            {
                patient.AddInsurancePolicy(i.ProviderName, i.PolicyNumber, i.GroupNumber, i.CoveragePercentage, i.StartDate, i.EndDate, i.IsPrimary);
            }
        }

        patient.UpdateClinicalProfile(request.BloodGroup, request.Allergies, request.MedicalAlerts, request.ChronicConditions, request.HighRiskFlags, registrar);

        await patientRepository.AddAsync(patient, cancellationToken);
        await patientRepository.SaveChangesAsync(cancellationToken);

        var dto = new PatientDto(
            patient.Id,
            patient.Mrn,
            patient.FirstName,
            patient.LastName,
            patient.FullName,
            patient.Gender,
            patient.DateOfBirth,
            patient.NationalId,
            patient.Phone,
            patient.Email,
            patient.StreetAddress,
            patient.City,
            patient.PostalCode,
            patient.PrimaryDoctorId,
            patient.Status,
            patient.IsConfidential);

        return Result<PatientDto>.Success(dto);
    }

    public async Task<Result> UpdatePatientDemographicsAsync(Guid patientId, UpdatePatientRequest request, string updatedBy, CancellationToken cancellationToken = default)
    {
        Domain.Patient.Patient? patient = await patientRepository.GetByIdAsync(patientId, cancellationToken);
        if (patient == null)
        {
            return Result.Failure(Error.NotFound("Patient.NotFound", $"Patient with ID '{patientId}' not found."));
        }

        if (patient.Status == PatientStatus.Merged || patient.Status == PatientStatus.Archived)
        {
            return Result.Failure(Error.Validation("Patient.Immutable", $"Patient record is in '{patient.Status}' state and cannot be modified directly."));
        }

        patient.UpdateDemographics(
            request.FirstName,
            request.LastName,
            request.MiddleName,
            request.Gender,
            request.DateOfBirth,
            request.Phone,
            request.Email,
            request.StreetAddress,
            request.City,
            request.PostalCode,
            request.IsConfidential,
            updatedBy,
            request.Reason);

        await patientRepository.UpdateAsync(patient, cancellationToken);
        await patientRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> TransitionPatientStatusAsync(Guid patientId, PatientStatus newStatus, string? reason = null, string? updatedBy = null, CancellationToken cancellationToken = default)
    {
        Domain.Patient.Patient? patient = await patientRepository.GetByIdAsync(patientId, cancellationToken);
        if (patient == null)
        {
            return Result.Failure(Error.NotFound("Patient.NotFound", $"Patient record with ID '{patientId}' not found."));
        }

        patient.TransitionStatus(newStatus, reason, updatedBy);
        await patientRepository.UpdateAsync(patient, cancellationToken);
        await patientRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RecordConsentAsync(Guid patientId, string consentType, bool isGranted, string? updatedBy = null, CancellationToken cancellationToken = default)
    {
        Domain.Patient.Patient? patient = await patientRepository.GetByIdAsync(patientId, cancellationToken);
        if (patient == null)
        {
            return Result.Failure(Error.NotFound("Patient.NotFound", $"Patient record with ID '{patientId}' not found."));
        }

        patient.AddConsent(consentType, isGranted, updatedBy);
        await patientRepository.UpdateAsync(patient, cancellationToken);
        await patientRepository.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> MergePatientsAsync(MergePatientRequest request, CancellationToken cancellationToken = default)
    {
        Domain.Patient.Patient? primary = await patientRepository.GetByIdAsync(request.PrimaryPatientId, cancellationToken);
        Domain.Patient.Patient? target = await patientRepository.GetByIdAsync(request.TargetPatientId, cancellationToken);

        if (primary == null || target == null)
        {
            return Result.Failure(Error.NotFound("Patient.MergeNotFound", "Primary or target patient record not found."));
        }

        if (primary.Id == target.Id)
        {
            return Result.Failure(Error.Validation("Patient.MergeSame", "Cannot merge a patient record into itself."));
        }

        target.MarkAsMerged(primary.Id, request.ApprovedBy, request.Reason);
        primary.AddTimelineEvent(
            PatientTimelineCategory.Merged,
            "PATIENT_RECORD_MERGED_PRIMARY",
            $"Merged secondary record MRN {target.Mrn} into this primary record. Reason: {request.Reason}",
            performedBy: request.ApprovedBy);

        await patientRepository.UpdateAsync(target, cancellationToken);
        await patientRepository.UpdateAsync(primary, cancellationToken);
        await patientRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
