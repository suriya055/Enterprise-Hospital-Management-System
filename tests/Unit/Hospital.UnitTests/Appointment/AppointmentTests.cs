using Hospital.Domain.Appointment.Common;
using Xunit;

namespace Hospital.UnitTests.Appointment;

public class AppointmentTests
{
    [Fact]
    public void CreateAppointment_InitializesWithBookedStatusAndTelehealthUrlIfApplicable()
    {
        // Arrange & Act
        Guid patientId = Guid.NewGuid();
        Guid doctorId = Guid.NewGuid();
        Guid departmentId = Guid.NewGuid();
        DateTime today = DateTime.UtcNow.Date;
        DateTimeOffset start = DateTimeOffset.UtcNow.AddHours(2);
        DateTimeOffset end = start.AddMinutes(30);

        var apt = new Domain.Appointment.Appointment(
            appointmentNumber: "APT-2026-9001",
            patientId: patientId,
            doctorProfileId: doctorId,
            departmentId: departmentId,
            roomId: null,
            appointmentDate: today,
            startUtc: start,
            endUtc: end,
            type: AppointmentType.Telemedicine,
            channel: AppointmentChannel.MobileApp,
            priority: AppointmentPriority.Routine,
            isTeleconsultation: true);

        // Assert
        Assert.Equal("APT-2026-9001", apt.AppointmentNumber);
        Assert.Equal(patientId, apt.PatientId);
        Assert.Equal(doctorId, apt.DoctorProfileId);
        Assert.Equal(AppointmentStatus.Booked, apt.Status);
        Assert.Equal(AppointmentType.Telemedicine, apt.Type);
        Assert.Equal(AppointmentChannel.MobileApp, apt.Channel);
        Assert.True(apt.IsTeleconsultation);
        Assert.NotNull(apt.TeleconsultationMeetingUrl);
        Assert.Single(apt.TimelineEvents);
    }

    [Fact]
    public void TransitionStatus_ValidWorkflowTransitions_UpdatesStatusAndTimeline()
    {
        // Arrange
        DateTime today = DateTime.UtcNow.Date;
        DateTimeOffset start = DateTimeOffset.UtcNow.AddHours(2);
        DateTimeOffset end = start.AddMinutes(30);

        var apt = new Domain.Appointment.Appointment(
            appointmentNumber: "APT-2026-9002",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            roomId: null,
            appointmentDate: today,
            startUtc: start,
            endUtc: end);

        // Act & Assert
        apt.TransitionStatus(AppointmentStatus.Confirmed, "Confirmed via SMS");
        Assert.Equal(AppointmentStatus.Confirmed, apt.Status);

        apt.TransitionStatus(AppointmentStatus.Arrived, "Patient arrived at reception");
        Assert.Equal(AppointmentStatus.Arrived, apt.Status);

        apt.TransitionStatus(AppointmentStatus.CheckedIn, "Vitals taken by nurse");
        Assert.Equal(AppointmentStatus.CheckedIn, apt.Status);

        apt.TransitionStatus(AppointmentStatus.Waiting, "Moved to waiting lounge");
        Assert.Equal(AppointmentStatus.Waiting, apt.Status);
        Assert.True(apt.IsReadyForConsultation());

        apt.TransitionStatus(AppointmentStatus.InConsultation, "Entered doctor chamber");
        Assert.Equal(AppointmentStatus.InConsultation, apt.Status);

        apt.TransitionStatus(AppointmentStatus.Completed, "Consultation finished");
        Assert.Equal(AppointmentStatus.Completed, apt.Status);

        Assert.Equal(7, apt.TimelineEvents.Count);
    }

    [Fact]
    public void CancelAppointment_SetsStatusCategoryReasonAndTimeline()
    {
        // Arrange
        var apt = new Domain.Appointment.Appointment(
            appointmentNumber: "APT-2026-9003",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            roomId: null,
            appointmentDate: DateTime.UtcNow.Date,
            startUtc: DateTimeOffset.UtcNow,
            endUtc: DateTimeOffset.UtcNow.AddMinutes(30));

        // Act
        Guid reasonId = Guid.NewGuid();
        apt.Cancel(CancelledByCategory.Patient, reasonId, "Patient had urgent travel", "PATIENT_PORTAL");

        // Assert
        Assert.Equal(AppointmentStatus.Cancelled, apt.Status);
        Assert.Equal(CancelledByCategory.Patient, apt.CancelledByCategory);
        Assert.Equal(reasonId, apt.CancellationReasonId);
        Assert.Equal("Patient had urgent travel", apt.CancellationNote);
        Assert.Equal("PATIENT_PORTAL", apt.CancelledBy);
    }

    [Fact]
    public void UpdateQueue_SetsQueueNumberPositionAndWaitTime()
    {
        // Arrange
        var apt = new Domain.Appointment.Appointment(
            appointmentNumber: "APT-2026-9004",
            patientId: Guid.NewGuid(),
            doctorProfileId: Guid.NewGuid(),
            departmentId: Guid.NewGuid(),
            roomId: null,
            appointmentDate: DateTime.UtcNow.Date,
            startUtc: DateTimeOffset.UtcNow,
            endUtc: DateTimeOffset.UtcNow.AddMinutes(30));

        // Act
        apt.UpdateQueue(queueNumber: 5, position: 2, waitTimeMinutes: 20);

        // Assert
        Assert.Equal(5, apt.QueueNumber);
        Assert.Equal(2, apt.QueuePosition);
        Assert.Equal(20, apt.EstimatedWaitTimeMinutes);
    }
}
