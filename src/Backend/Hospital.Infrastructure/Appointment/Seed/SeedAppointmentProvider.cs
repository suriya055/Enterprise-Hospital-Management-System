using Hospital.Domain.Appointment;
using Hospital.Domain.Appointment.Common;

namespace Hospital.Infrastructure.Appointment.Seed;

public static class SeedAppointmentProvider
{
    public static List<Domain.Appointment.Appointment> GetSeedAppointments(
        Guid defaultPatientId,
        Guid defaultDoctorId,
        Guid defaultDepartmentId)
    {
        DateTime today = DateTime.UtcNow.Date;
        DateTimeOffset now = DateTimeOffset.UtcNow;

        var apt1 = new Domain.Appointment.Appointment(
            appointmentNumber: "APT-2026-000101",
            patientId: defaultPatientId,
            doctorProfileId: defaultDoctorId,
            departmentId: defaultDepartmentId,
            roomId: null,
            appointmentDate: today,
            startUtc: now.AddHours(1),
            endUtc: now.AddHours(1).AddMinutes(30),
            type: AppointmentType.NewPatient,
            channel: AppointmentChannel.Reception,
            priority: AppointmentPriority.Routine);

        apt1.UpdateQueue(queueNumber: 1, position: 1, waitTimeMinutes: 15);

        return [apt1];
    }
}
