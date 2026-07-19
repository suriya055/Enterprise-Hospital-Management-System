using Hospital.Application.Appointment.Models;
using Hospital.Application.Authorization;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Appointment.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Appointment;

public static class AppointmentEndpoints
{
    public static IEndpointRouteBuilder MapAppointmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder appointmentGroup = endpoints.MapGroup("api/v1/appointments")
            .WithTags("Appointment Management");

        // --- Appointment Search & Queries ---
        appointmentGroup.MapGet("/", (int? pageNumber, int? pageSize, string? searchTerm) =>
        {
            var paged = new PagedResult<AppointmentDto>([], 0, pageNumber ?? 1, pageSize ?? 20);
            return Results.Ok(paged);
        })
        .WithName("SearchAppointments")
        .RequireAuthorization(Permissions.Appointments.Read);

        appointmentGroup.MapGet("/calendar", (Guid doctorProfileId, DateTime date) =>
        {
            var projection = new CalendarProjectionDto(doctorProfileId, date.Date, []);
            return Results.Ok(projection);
        })
        .WithName("GetCalendarProjection")
        .RequireAuthorization(Permissions.Appointments.Read);

        appointmentGroup.MapPost("/", (BookAppointmentRequest request) =>
        {
            var apt = new AppointmentDto(
                Guid.NewGuid(),
                "APT-2026-000200",
                request.PatientId,
                request.DoctorProfileId,
                request.DepartmentId,
                request.RoomId,
                request.AppointmentDate,
                request.StartUtc,
                request.EndUtc,
                (int)(request.EndUtc - request.StartUtc).TotalMinutes,
                AppointmentStatus.Booked,
                request.Type,
                request.Channel,
                request.Priority,
                1,
                1,
                15,
                request.IsTeleconsultation,
                request.IsTeleconsultation ? "https://telehealth.hospital.org/meet/demo" : null);
            return Results.Created($"/api/v1/appointments/{apt.Id}", apt);
        })
        .WithName("BookAppointment")
        .RequireAuthorization(Permissions.Appointments.Create);

        appointmentGroup.MapPut("/{id:guid}/status", (Guid id, AppointmentStatus status, string? reason) =>
        {
            return Results.Ok(new { Message = $"Appointment {id} status updated to {status}. Reason: {reason ?? "N/A"}" });
        })
        .WithName("TransitionAppointmentStatus")
        .RequireAuthorization(Permissions.Appointments.Update);

        appointmentGroup.MapDelete("/{id:guid}/cancel", (Guid id, CancelledByCategory category, string? note) =>
        {
            return Results.Ok(new { Message = $"Appointment {id} cancelled by {category}. Note: {note ?? "N/A"}" });
        })
        .WithName("CancelAppointment")
        .RequireAuthorization(Permissions.Appointments.Cancel);

        return endpoints;
    }
}
