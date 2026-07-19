namespace Hospital.Domain.Doctor.ValueObjects;

public sealed record ConsultationFeeStructure(
    decimal OpdConsultationFee,
    decimal FollowUpFee,
    decimal EmergencyFee,
    decimal TeleconsultationFee,
    string Currency = "USD");

public sealed record SlotConfiguration(
    int SlotDurationMinutes = 15,
    int BufferTimeMinutes = 5,
    int MaxDailyAppointments = 30,
    bool AllowOverbooking = false);

public sealed record ClinicalPrivilegeFlags(
    bool CanAdmitInpatient = true,
    bool CanPerformSurgery = false,
    bool CanConsultOpd = true,
    bool CanConsultTelemedicine = true,
    bool CanOrderControlledSubstances = true);
