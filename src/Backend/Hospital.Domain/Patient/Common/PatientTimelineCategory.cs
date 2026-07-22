namespace Hospital.Domain.Patient.Common;

public enum PatientTimelineCategory
{
    PatientRegistered = 1,
    PatientUpdated = 2,
    InsuranceChanged = 3,
    EmergencyContactAdded = 4,
    ClinicalAlertsUpdated = 5,
    ConsentSigned = 6,
    ConsentRevoked = 7,
    Merged = 8,
    StatusChanged = 9,
    AppointmentCreated = 10,
    ConsultationCompleted = 11,
}
