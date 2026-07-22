using Hospital.Application.MasterData.Models;
using Hospital.Application.Patient.Abstractions;
using Hospital.Application.Patient.Models;
using Hospital.Domain.Patient;
using Hospital.Domain.Patient.Common;
using Hospital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Patient;

public sealed class PatientRepository : IPatientRepository
{
    private readonly HospitalDbContext dbContext;

    public PatientRepository(HospitalDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<Domain.Patient.Patient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Patients
            .Include(p => p.ClinicalProfile)
            .Include(p => p.EmergencyContacts)
            .Include(p => p.InsurancePolicies)
            .Include(p => p.Consents).ThenInclude(c => c.Versions)
            .Include(p => p.TimelineEvents)
            .Include(p => p.Identifiers)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Domain.Patient.Patient?> GetByMrnAsync(string mrn, CancellationToken cancellationToken = default)
    {
        string normalized = mrn.Trim().ToUpperInvariant();
        return await dbContext.Patients
            .Include(p => p.ClinicalProfile)
            .Include(p => p.EmergencyContacts)
            .Include(p => p.InsurancePolicies)
            .Include(p => p.Consents).ThenInclude(c => c.Versions)
            .Include(p => p.TimelineEvents)
            .Include(p => p.Identifiers)
            .FirstOrDefaultAsync(p => p.Mrn == normalized, cancellationToken);
    }

    public async Task<PagedResult<PatientDto>> SearchAsync(
        string? searchTerm,
        string? genderFilter,
        string? statusFilter,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Domain.Patient.Patient> query = dbContext.Patients.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim().ToLowerInvariant();
            query = query.Where(p =>
                p.Mrn.ToLower().Contains(term) ||
                p.FirstName.ToLower().Contains(term) ||
                p.LastName.ToLower().Contains(term) ||
                (p.Phone != null && p.Phone.Contains(term)) ||
                (p.Email != null && p.Email.ToLower().Contains(term)) ||
                (p.NationalId != null && p.NationalId.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(genderFilter))
        {
            string gender = genderFilter.Trim().ToUpperInvariant();
            query = query.Where(p => p.Gender == gender);
        }

        if (!string.IsNullOrWhiteSpace(statusFilter) && Enum.TryParse(statusFilter, true, out PatientStatus parsedStatus))
        {
            query = query.Where(p => p.Status == parsedStatus);
        }

        int totalCount = await query.CountAsync(cancellationToken);

        List<PatientDto> items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PatientDto(
                p.Id,
                p.Mrn,
                p.FirstName,
                p.LastName,
                p.FullName,
                p.Gender,
                p.DateOfBirth,
                p.NationalId,
                p.Phone,
                p.Email,
                p.StreetAddress,
                p.City,
                p.PostalCode,
                p.PrimaryDoctorId,
                p.Status,
                p.IsConfidential))
            .ToListAsync(cancellationToken);

        return new PagedResult<PatientDto>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<List<DuplicateMatchResult>> CheckDuplicatesAsync(
        string firstName,
        string lastName,
        DateTimeOffset dateOfBirth,
        string? nationalId,
        string? phone,
        CancellationToken cancellationToken = default)
    {
        var results = new List<DuplicateMatchResult>();
        string cleanFirst = firstName.Trim().ToLowerInvariant();
        string cleanLast = lastName.Trim().ToLowerInvariant();
        string? cleanNationalId = nationalId?.Trim();
        string? cleanPhone = phone?.Trim();

        // 1. High Confidence: Match on National ID
        if (!string.IsNullOrWhiteSpace(cleanNationalId))
        {
            List<Domain.Patient.Patient> nationalIdMatches = await dbContext.Patients
                .AsNoTracking()
                .Where(p => p.NationalId == cleanNationalId)
                .ToListAsync(cancellationToken);

            foreach (var match in nationalIdMatches)
            {
                results.Add(new DuplicateMatchResult(
                    match.Id,
                    match.Mrn,
                    match.FullName,
                    match.DateOfBirth,
                    match.Phone,
                    match.NationalId,
                    IdentityConfidenceLevel.High,
                    $"Exact match on Government National ID: '{cleanNationalId}'."));
            }
        }

        // 2. Medium Confidence: Match on DOB + Phone
        if (!string.IsNullOrWhiteSpace(cleanPhone))
        {
            List<Domain.Patient.Patient> dobPhoneMatches = await dbContext.Patients
                .AsNoTracking()
                .Where(p => p.DateOfBirth.Date == dateOfBirth.Date && p.Phone == cleanPhone)
                .ToListAsync(cancellationToken);

            foreach (var match in dobPhoneMatches)
            {
                if (!results.Any(r => r.CandidatePatientId == match.Id))
                {
                    results.Add(new DuplicateMatchResult(
                        match.Id,
                        match.Mrn,
                        match.FullName,
                        match.DateOfBirth,
                        match.Phone,
                        match.NationalId,
                        IdentityConfidenceLevel.Medium,
                        $"Match on Date of Birth ({dateOfBirth:yyyy-MM-dd}) and Phone ({cleanPhone})."));
                }
            }
        }

        // 3. Low Confidence: Match on First Name + Last Name + DOB
        List<Domain.Patient.Patient> nameDobMatches = await dbContext.Patients
            .AsNoTracking()
            .Where(p => p.DateOfBirth.Date == dateOfBirth.Date &&
                        p.FirstName.ToLower() == cleanFirst &&
                        p.LastName.ToLower() == cleanLast)
            .ToListAsync(cancellationToken);

        foreach (var match in nameDobMatches)
        {
            if (!results.Any(r => r.CandidatePatientId == match.Id))
            {
                results.Add(new DuplicateMatchResult(
                    match.Id,
                    match.Mrn,
                    match.FullName,
                    match.DateOfBirth,
                    match.Phone,
                    match.NationalId,
                    IdentityConfidenceLevel.Low,
                    $"Match on Full Name ({firstName} {lastName}) and Date of Birth ({dateOfBirth:yyyy-MM-dd})."));
            }
        }

        return results;
    }

    public async Task AddAsync(Domain.Patient.Patient patient, CancellationToken cancellationToken = default)
    {
        await dbContext.Patients.AddAsync(patient, cancellationToken);
    }

    public Task UpdateAsync(Domain.Patient.Patient patient, CancellationToken cancellationToken = default)
    {
        dbContext.Patients.Update(patient);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
